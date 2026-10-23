import{Dt as e,Gt as t,It as n,Jt as r,K as i,Kt as a,Lt as o,Mt as s,Ot as c,Q as l,Rt as u,Vt as d,W as f,Wt as p,X as m,Xt as h,Zt as g,bn as _,dt as v,fn as y,gn as b,gt as x,ht as S,q as C,qt as w,tt as T,xt as E,yt as D}from"./_debug_node-chunk-gxBIb-3J.js";import{s as O}from"./index-US-2WJuX.js";import{a as k,i as A,n as j,r as M}from"./keycloakify-angular-login-tokens-make-user-confirm-password-DBWGWE8g.js";import{t as N}from"./keycloakify-angular-login-classes-component-reference-wRFRLxEB.js";import{t as P}from"./keycloakify-angular-login-components-logout-other-sessions-w_Phg9fV.js";import{a as F,t as I}from"./KcPage-DVPFwPD4.js";var L=[`headerNode`],R=[`infoNode`],z=[`socialProvidersNode`],B=()=>[`kcButtonClass`,`kcButtonPrimaryClass`,`kcButtonLargeClass`],V=()=>[`kcButtonClass`,`kcButtonDefaultClass`,`kcButtonLargeClass`],H=()=>[`kcButtonClass`,`kcButtonPrimaryClass`,`kcButtonBlockClass`,`kcButtonLargeClass`];function U(e,t){if(e&1&&a(0),e&2){let e=E();r(` `,e.i18n.msgStr(`recovery-code-config-header`),`
`)}}function W(e,t){if(e&1&&(x(0,`li`)(1,`span`),a(2),S(),a(3),S()),e&2){let e=t.$implicit,n=t.$index;C(2),r(``,n+1,`:`),C(),h(` `,e.slice(0,4),`-`,e.slice(4,8),`-`,e.slice(8),` `)}}function G(t,n){if(t&1&&(v(0,`input`,22),x(1,`button`,23),a(2),S()),t&2){let t=E();e(`kcClass`,c(5,B))(`value`,t.i18n.msgStr(`recovery-codes-action-complete`))(`disabled`,!t.toggleRecoveryCodesConfirmation()),C(),e(`kcClass`,c(6,V)),C(),r(` `,t.i18n.msgStr(`recovery-codes-action-cancel`),` `)}}function K(t,n){if(t&1&&v(0,`input`,22),t&2){let t=E();e(`kcClass`,c(3,H))(`value`,t.i18n.msgStr(`recovery-codes-action-complete`))(`disabled`,!t.toggleRecoveryCodesConfirmation())}}var q=(()=>{class c extends N{constructor(){super(),this.kcContext=b(j),this.i18n=b(M),this.loginResourceInjectorService=b(I),this.doUseDefaultCss=b(k),this.classes=b(A),this.displayRequiredFields=!1,this.displayInfo=!0,this.displayMessage=this.kcContext.messagesPerField.existsError(`password`),this.headerNode=O(`headerNode`),this.infoNode=O(`infoNode`),this.socialProvidersNode=O(`socialProvidersNode`),this.toggleRecoveryCodesConfirmation=_(!1),this.olRecoveryCodesListId=`kc-recovery-codes-list`}ngAfterViewInit(){this.loginResourceInjectorService.insertAdditionalScripts([{type:`text/javascript`,id:`${this.olRecoveryCodesListId}-script`,textContent:`
                    /* copy recovery codes  */
                    function copyRecoveryCodes() {
                        var tmpTextarea = document.createElement("textarea");
                        var codes = document.querySelectorAll("#${this.olRecoveryCodesListId} li");
                        for (i = 0; i < codes.length; i++) {
                            tmpTextarea.value = tmpTextarea.value + codes[i].innerText + "\\n";
                        }
                        document.body.appendChild(tmpTextarea);
                        tmpTextarea.select();
                        document.execCommand("copy");
                        document.body.removeChild(tmpTextarea);
                    }

                    var copyButton = document.getElementById("copyRecoveryCodes");
                    copyButton && copyButton.addEventListener("click", function () {
                        copyRecoveryCodes();
                    });

                    /* download recovery codes  */
                    function formatCurrentDateTime() {
                        var dt = new Date();
                        var options = {
                            month: 'long',
                            day: 'numeric',
                            year: 'numeric',
                            hour: 'numeric',
                            minute: 'numeric',
                            timeZoneName: 'short'
                        };

                        return dt.toLocaleString('en-US', options);
                    }

                    function parseRecoveryCodeList() {
                        var recoveryCodes = document.querySelectorAll("#${this.olRecoveryCodesListId} li");
                        var recoveryCodeList = "";

                        for (var i = 0; i < recoveryCodes.length; i++) {
                            var recoveryCodeLiElement = recoveryCodes[i].innerText;
                            recoveryCodeList += recoveryCodeLiElement + "\\r\\n";
                        }

                        return recoveryCodeList;
                    }

                    function buildDownloadContent() {
                        var recoveryCodeList = parseRecoveryCodeList();
                        var dt = new Date();
                        var options = {
                            month: 'long',
                            day: 'numeric',
                            year: 'numeric',
                            hour: 'numeric',
                            minute: 'numeric',
                            timeZoneName: 'short'
                        };

                        return fileBodyContent =
                            ${JSON.stringify(this.i18n.msgStr(`recovery-codes-download-file-header`))} + "\\n\\n" +
                            recoveryCodeList + "\\n" +
                            ${JSON.stringify(this.i18n.msgStr(`recovery-codes-download-file-description`))} + "\\n\\n" +
                            ${JSON.stringify(this.i18n.msgStr(`recovery-codes-download-file-date`))} + " " + formatCurrentDateTime();
                    }

                    function setUpDownloadLinkAndDownload(filename, text) {
                        var el = document.createElement('a');
                        el.setAttribute('href', 'data:text/plain;charset=utf-8,' + encodeURIComponent(text));
                        el.setAttribute('download', filename);
                        el.style.display = 'none';
                        document.body.appendChild(el);
                        el.click();
                        document.body.removeChild(el);
                    }

                    function downloadRecoveryCodes() {
                        setUpDownloadLinkAndDownload('kc-download-recovery-codes.txt', buildDownloadContent());
                    }

                    var downloadButton = document.getElementById("downloadRecoveryCodes");
                    downloadButton && downloadButton.addEventListener("click", downloadRecoveryCodes);

                    /* print recovery codes */
                    function buildPrintContent() {
                        var recoveryCodeListHTML = document.getElementById('${this.olRecoveryCodesListId}').innerHTML;
                        var styles =
                            \`@page { size: auto;  margin-top: 0; }
                            body { width: 480px; }
                            div { list-style-type: none; font-family: monospace }
                            p:first-of-type { margin-top: 48px }\`;

                        return printFileContent =
                            "<html><style>" + styles + "</style><body>" +
                            "<title>kc-download-recovery-codes</title>" +
                            "<p>" + ${JSON.stringify(this.i18n.msgStr(`recovery-codes-download-file-header`))} + "</p>" +
                            "<div>" + recoveryCodeListHTML + "</div>" +
                            "<p>" + ${JSON.stringify(this.i18n.msgStr(`recovery-codes-download-file-description`))} + "</p>" +
                            "<p>" + ${JSON.stringify(this.i18n.msgStr(`recovery-codes-download-file-date`))} + " " + formatCurrentDateTime() + "</p>" +
                            "</body></html>";
                    }

                    function printRecoveryCodes() {
                        var w = window.open();
                        w.document.write(buildPrintContent());
                        w.print();
                        w.close();
                    }

                    var printButton = document.getElementById("printRecoveryCodes");
                    printButton && printButton.addEventListener("click", printRecoveryCodes);
                `}])}static{this.ɵfac=function(e){return new(e||c)}}static{this.ɵcmp=T({type:c,selectors:[[`kc-login-recovery-authn-code-config`]],viewQuery:function(e,t){e&1&&g(t.headerNode,L,5)(t.infoNode,R,5)(t.socialProvidersNode,z,5),e&2&&s(3)},features:[i([{provide:N,useExisting:y(()=>c)}]),f],decls:36,vars:19,consts:[[`headerNode`,``],[`aria-label`,`Warning alert`,1,`pf-c-alert`,`pf-m-warning`,`pf-m-inline`,3,`kcClass`],[1,`pf-c-alert__icon`],[`aria-hidden`,`true`,1,`pficon-warning-triangle-o`],[1,`pf-c-alert__title`],[1,`pf-screen-reader`],[1,`pf-c-alert__description`],[3,`id`,`kcClass`],[3,`kcClass`],[`id`,`printRecoveryCodes`,`type`,`button`,1,`pf-c-button`,`pf-m-link`],[`aria-hidden`,`true`,1,`pficon-print`],[`id`,`downloadRecoveryCodes`,`type`,`button`,1,`pf-c-button`,`pf-m-link`],[`aria-hidden`,`true`,1,`pficon-save`],[`id`,`copyRecoveryCodes`,`type`,`button`,1,`pf-c-button`,`pf-m-link`],[`aria-hidden`,`true`,1,`pficon-blueprint`],[1,`checkbox`,3,`kcClass`],[`for`,`kcRecoveryCodesConfirmationCheck`],[`type`,`checkbox`,`id`,`kcRecoveryCodesConfirmationCheck`,`name`,`kcRecoveryCodesConfirmationCheck`,3,`change`,`kcClass`,`checked`],[`id`,`kc-recovery-codes-settings-form`,`method`,`post`,3,`action`,`kcClass`],[`type`,`hidden`,`name`,`generatedRecoveryAuthnCodes`,3,`value`],[`type`,`hidden`,`name`,`generatedAt`,3,`value`],[`type`,`hidden`,`id`,`userLabel`,`name`,`userLabel`,3,`value`],[`type`,`submit`,`id`,`saveRecoveryAuthnCodesBtn`,3,`kcClass`,`value`,`disabled`],[`type`,`submit`,`id`,`cancelRecoveryAuthnCodesBtn`,`name`,`cancel-aia`,`value`,`true`,3,`kcClass`]],template:function(i,s){if(i&1&&(p(0,U,1,1,`ng-template`,null,0,t),x(2,`div`,1)(3,`div`,2),v(4,`i`,3),S(),x(5,`h4`,4)(6,`span`,5),a(7,`Warning alert:`),S(),a(8),S(),x(9,`div`,6)(10,`p`),a(11),S()()(),x(12,`ol`,7),o(13,W,4,4,`li`,null,u),S(),x(15,`div`,8)(16,`button`,9),v(17,`i`,10),a(18),S(),x(19,`button`,11),v(20,`i`,12),a(21),S(),x(22,`button`,13),v(23,`i`,14),a(24),S()(),x(25,`div`,15)(26,`label`,16)(27,`input`,17),D(`change`,function(e){return s.toggleRecoveryCodesConfirmation.set(e.target.checked)}),S(),a(28),S()(),x(29,`form`,18),v(30,`input`,19)(31,`input`,20)(32,`input`,21)(33,`kc-logout-other-sessions`),l(34,G,3,7)(35,K,1,4,`input`,22),S()),i&2){let t=s.kcContext.recoveryAuthnCodesConfigBean,i=s.kcContext.isAppInitiatedAction;C(2),e(`kcClass`,`kcRecoveryCodesWarning`),C(6),r(` `,s.i18n.msgStr(`recovery-code-config-warning-title`),` `),C(3),w(s.i18n.msgStr(`recovery-code-config-warning-message`)),C(),e(`id`,s.olRecoveryCodesListId)(`kcClass`,`kcRecoveryCodesList`),C(),n(t.generatedRecoveryAuthnCodesList),C(2),e(`kcClass`,`kcRecoveryCodesActions`),C(3),r(` `,s.i18n.msgStr(`recovery-codes-print`),` `),C(3),r(` `,s.i18n.msgStr(`recovery-codes-download`),` `),C(3),r(` `,s.i18n.msgStr(`recovery-codes-copy`),` `),C(),e(`kcClass`,`kcFormOptionsClass`),C(2),e(`kcClass`,`kcCheckInputClass`)(`checked`,s.toggleRecoveryCodesConfirmation()),C(),r(` `,s.i18n.msgStr(`recovery-codes-confirmation-message`),` `),C(),e(`action`,s.kcContext.url.loginAction,d)(`kcClass`,`kcFormGroupClass`),C(),e(`value`,t.generatedRecoveryAuthnCodesAsString),C(),e(`value`,t.generatedAt),C(),e(`value`,s.i18n.msgStr(`recovery-codes-label-default`)),C(2),m(i?34:35)}},dependencies:[F,P],encapsulation:2,changeDetection:0})}}return c})();export{q as LoginRecoveryAuthnCodeConfigComponent};