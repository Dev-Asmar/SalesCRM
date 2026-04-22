(function () {
    if (window.showDecisionConfirmDialog) {
        return;
    }

    function ensureStyles() {
        if (document.getElementById("decision-confirm-dialog-styles")) {
            return;
        }

        var style = document.createElement("style");
        style.id = "decision-confirm-dialog-styles";
        style.textContent = `
            .decision-confirm-overlay {
                position: fixed;
                inset: 0;
                background: rgba(15, 23, 42, 0.45);
                backdrop-filter: blur(4px);
                display: flex;
                align-items: center;
                justify-content: center;
                z-index: 2000;
                animation: decisionFadeIn 180ms ease-out;
            }

            .decision-confirm-dialog {
                width: min(92vw, 460px);
                border-radius: 16px;
                background: linear-gradient(180deg, #ffffff 0%, #f8fafc 100%);
                box-shadow: 0 24px 60px rgba(15, 23, 42, 0.25);
                border: 1px solid rgba(148, 163, 184, 0.25);
                overflow: hidden;
                transform: translateY(6px);
                animation: decisionSlideIn 220ms ease-out forwards;
            }

            .decision-confirm-header {
                padding: 18px 22px 8px;
                display: flex;
                align-items: center;
                gap: 12px;
            }

            .decision-confirm-icon {
                width: 36px;
                height: 36px;
                border-radius: 10px;
                display: inline-flex;
                align-items: center;
                justify-content: center;
                background: rgba(239, 68, 68, 0.12);
                color: #dc2626;
                font-size: 18px;
            }

            .decision-confirm-title {
                margin: 0;
                font-size: 1.05rem;
                font-weight: 700;
                color: #0f172a;
            }

            .decision-confirm-body {
                padding: 0 22px 20px;
                color: #334155;
                font-size: 0.96rem;
                line-height: 1.5;
            }

            .decision-confirm-footer {
                display: flex;
                justify-content: flex-end;
                gap: 10px;
                padding: 14px 22px 20px;
            }

            .decision-btn {
                border: 0;
                border-radius: 10px;
                padding: 9px 18px;
                font-weight: 600;
                transition: all 0.2s ease;
            }

            .decision-btn-no {
                background: #e2e8f0;
                color: #1e293b;
            }

            .decision-btn-no:hover {
                background: #cbd5e1;
            }

            .decision-btn-yes {
                background: linear-gradient(135deg, #2563eb, #1d4ed8);
                color: #fff;
            }

            .decision-btn-yes:hover {
                filter: brightness(1.05);
                transform: translateY(-1px);
            }

            @keyframes decisionFadeIn {
                from { opacity: 0; }
                to { opacity: 1; }
            }

            @keyframes decisionSlideIn {
                from { opacity: 0; transform: translateY(14px) scale(0.98); }
                to { opacity: 1; transform: translateY(0) scale(1); }
            }
        `;

        document.head.appendChild(style);
    }

    window.showDecisionConfirmDialog = function (options) {
        ensureStyles();

        var config = options || {};
        var title = config.title || "Confirm Decision";
        var message = config.message || "Once you submit this decision, you cannot reverse it.";
        var yesText = config.yesText || "Yes";
        var noText = config.noText || "No";

        return new Promise(function (resolve) {
            var overlay = document.createElement("div");
            overlay.className = "decision-confirm-overlay";

            overlay.innerHTML = `
                <div class="decision-confirm-dialog" role="dialog" aria-modal="true" aria-label="${title}">
                    <div class="decision-confirm-header">
                        <span class="decision-confirm-icon"><i class="fas fa-shield-alt"></i></span>
                        <h5 class="decision-confirm-title">${title}</h5>
                    </div>
                    <div class="decision-confirm-body">${message}</div>
                    <div class="decision-confirm-footer">
                        <button type="button" class="decision-btn decision-btn-no">${noText}</button>
                        <button type="button" class="decision-btn decision-btn-yes">${yesText}</button>
                    </div>
                </div>
            `;

            function cleanup(result) {
                document.removeEventListener("keydown", onKeyDown);
                if (overlay.parentNode) {
                    overlay.parentNode.removeChild(overlay);
                }
                resolve(result);
            }

            function onKeyDown(e) {
                if (e.key === "Escape") {
                    cleanup(false);
                }
            }

            overlay.addEventListener("click", function (e) {
                if (e.target === overlay) {
                    cleanup(false);
                }
            });

            overlay.querySelector(".decision-btn-no").addEventListener("click", function () {
                cleanup(false);
            });

            overlay.querySelector(".decision-btn-yes").addEventListener("click", function () {
                cleanup(true);
            });

            document.addEventListener("keydown", onKeyDown);
            document.body.appendChild(overlay);
        });
    };
})();
