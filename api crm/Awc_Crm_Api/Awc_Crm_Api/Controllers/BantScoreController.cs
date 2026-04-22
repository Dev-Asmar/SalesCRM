using Awc_Crm_Api.DTOs;
using Awc_Crm_Api.Repositories;
using Awc_Crm_Api.Services;
using Microsoft.AspNetCore.Mvc;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace Awc_Crm_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BantScoreController : ControllerBase

    {
        private readonly IBantAnalysis _bantAnalysis;

        public BantScoreController(IBantAnalysis bantAnalysis)
        {
            _bantAnalysis = bantAnalysis;
        }

        [HttpPost("bantScore")]
        public IActionResult GetBantScore(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required.");

            try
            {
                using var docxStream = file.OpenReadStream();
                var result = ExtractNormalizedScores(docxStream);

                if (result == null)
                    return BadRequest(new
                    {
                        Error = "Could not find an embedded Excel workbook with a 'Normalized Score' column."
                    });

                string decision = result.Total >= 350 ? "GO"
                                : result.Total <= 300 ? "NO-GO"
                                : "REVIEW";

                return Ok(new
                {
                    TotalNormalizedScore = result.Total,
                    RowScores = result.RowScores,
                    Decision = decision
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        // ── Main extraction ───────────────────────────────────────────────────────

        private ScoreResult? ExtractNormalizedScores(Stream docxStream)
        {
            using var zip = new ZipArchive(docxStream, ZipArchiveMode.Read, leaveOpen: true);

            // The embedded Excel lives inside word/embeddings/ —
            // it can be .xls (Excel 97-2003) or .xlsx (modern)
            var excelEntry = zip.Entries.FirstOrDefault(e =>
                e.FullName.StartsWith("word/embeddings/", StringComparison.OrdinalIgnoreCase) &&
                (e.Name.EndsWith(".xls", StringComparison.OrdinalIgnoreCase) ||
                 e.Name.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)));

            if (excelEntry == null) return null;

            using var excelStream = excelEntry.Open();
            using var ms = new MemoryStream();
            excelStream.CopyTo(ms);
            ms.Position = 0;

            IWorkbook workbook = excelEntry.Name.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)
                ? new XSSFWorkbook(ms)      // .xlsx
                : new HSSFWorkbook(ms);     // .xls

            return ReadNormalizedScores(workbook);
        }

        // ── Excel reader ──────────────────────────────────────────────────────────

        private ScoreResult? ReadNormalizedScores(IWorkbook workbook)
        {
            var sheet = workbook.GetSheetAt(0);
            if (sheet == null) return null;

            // ── Step 1: find the "Normalized Score" column index ──────────────────
            int normalizedColIdx = -1;

            for (int r = sheet.FirstRowNum; r <= sheet.LastRowNum; r++)
            {
                var row = sheet.GetRow(r);
                if (row == null) continue;

                for (int c = row.FirstCellNum; c < row.LastCellNum; c++)
                {
                    string cellText = GetCellText(row.GetCell(c));
                    if (cellText.Replace("\n", " ")
                                .Replace("\r", "")
                                .Trim()
                                .Equals("Normalized Score", StringComparison.OrdinalIgnoreCase))
                    {
                        normalizedColIdx = c;
                        break;
                    }
                }
                if (normalizedColIdx != -1) break;
            }

            if (normalizedColIdx == -1) return null;

            // ── Step 2: collect all numeric values in that column ─────────────────
            //    Skip: header rows (non-numeric), section header rows, total row
            var rowScores = new List<int>();

            for (int r = sheet.FirstRowNum + 1; r <= sheet.LastRowNum; r++)
            {
                var row = sheet.GetRow(r);
                if (row == null) continue;

                var cell = row.GetCell(normalizedColIdx);
                if (cell == null) continue;

                // Only collect real numeric cells (formulas resolve to a number too)
                double? value = GetNumericValue(cell);
                if (value == null) continue;

                int intVal = (int)Math.Round(value.Value);

                // Skip the grand-total row: Weight column (second-to-last) sums to 100
                // The total row has the grand total (≥ 100) — detect it by checking if
                // the Weight cell also has 100 in the same row
                if (IsTotalRow(row, normalizedColIdx)) continue;

                rowScores.Add(intVal);
            }

            if (rowScores.Count == 0) return null;

            return new ScoreResult(rowScores.Sum(), rowScores);
        }

        // ── Helpers ───────────────────────────────────────────────────────────────

        /// <summary>
        /// Detects the grand-total row: it has NO value in the criteria/number
        /// column (col 0) and the weight column contains 100.
        /// </summary>
        private bool IsTotalRow(IRow row, int normalizedColIdx)
        {
            // Check that col 0 (S.No.) is empty
            string col0 = GetCellText(row.GetCell(0));
            if (!string.IsNullOrWhiteSpace(col0)) return false;

            // Check that the cell just before the Normalized Score column equals 100
            // (that's the Weight column summing to 100 in the total row)
            if (normalizedColIdx <= 0) return false;
            double? weightTotal = GetNumericValue(row.GetCell(normalizedColIdx - 1));
            return weightTotal.HasValue && Math.Abs(weightTotal.Value - 100) < 0.01;
        }

        private double? GetNumericValue(ICell? cell)
        {
            if (cell == null) return null;

            return cell.CellType switch
            {
                CellType.Numeric => cell.NumericCellValue,
                CellType.Formula => cell.CachedFormulaResultType == CellType.Numeric
                                    ? cell.NumericCellValue
                                    : null,
                _ => null
            };
        }

        private string GetCellText(ICell? cell)
        {
            if (cell == null) return string.Empty;
            return cell.CellType switch
            {
                CellType.String => cell.StringCellValue ?? string.Empty,
                CellType.Numeric => cell.NumericCellValue.ToString(),
                CellType.Formula => cell.CachedFormulaResultType == CellType.String
                                    ? cell.StringCellValue
                                    : cell.CachedFormulaResultType == CellType.Numeric
                                      ? cell.NumericCellValue.ToString()
                                      : string.Empty,
                _ => string.Empty
            };
        }

        // ── DTOs ──────────────────────────────────────────────────────────────────
        private record ScoreResult(int Total, List<int> RowScores);



//-Post Api
        [HttpPost("Save-bantScore")]
        public async Task<IActionResult> SaveBant([FromBody] SaveLeadBantRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request");

            if (string.IsNullOrEmpty(request.SalesStatus))
                return BadRequest("SalesStatus is required");

            var result = await _bantAnalysis.SaveLeadBantAsync(request);

            if (!result.Success)
                return StatusCode(500, result);

            return Ok(result);
        }

    }
}







