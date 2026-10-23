import{$ as e,$t as t,At as n,Bt as r,Cn as i,Ct as a,Jt as o,K as s,Kt as c,Pt as l,Qt as u,Rt as d,Ut as f,W as p,Xt as m,Yt as h,Z as g,_t as _,hn as v,kt as y,nt as b,pt as x,q as S,qt as C,vt as w,xt as T,yn as E,zt as D}from"./_debug_node-chunk-B38eofjK.js";import{c as O}from"./index-CRpUYWjQ.js";import{a as k,i as A,n as j,r as M}from"./keycloakify-angular-login-tokens-make-user-confirm-password-DC3DMXJg.js";import{t as N}from"./keycloakify-angular-login-classes-component-reference-wRFRLxEB.js";import{t as P}from"./keycloakify-angular-login-components-logout-other-sessions-DYhjez2e.js";import{a as F,t as I}from"./KcPage-Bc8D2TMU.js";var L=[`headerNode`],R=[`infoNode`],z=[`socialProvidersNode`],B=()=>[`kcButtonClass`,`kcButtonPrimaryClass`,`kcButtonLargeClass`],V=()=>[`kcButtonClass`,`kcButtonDefaultClass`,`kcButtonLargeClass`],H=()=>[`kcButtonClass`,`kcButtonPrimaryClass`,`kcButtonBlockClass`,`kcButtonLargeClass`];function U(e,t){if(e&1&&o(0),e&2){let e=a();m(` `,e.i18n.msgStr(`recovery-code-config-header`),`
`)}}function W(e,t){if(e&1&&(w(0,`li`)(1,`span`),o(2),_(),o(3),_()),e&2){let e=t.$implicit,n=t.$index;S(2),m(``,n+1,`:`),S(),u(` `,e.slice(0,4),`-`,e.slice(4,8),`-`,e.slice(8),` `)}}function G(e,t){if(e&1&&(x(0,`input`,22),w(1,`button`,23),o(2),_()),e&2){let e=a();y(`kcClass`,n(5,B))(`value`,e.i18n.msgStr(`recovery-codes-action-complete`))(`disabled`,!e.toggleRecoveryCodesConfirmation()),S(),y(`kcClass`,n(6,V)),S(),m(` `,e.i18n.msgStr(`recovery-codes-action-cancel`),` `)}}function K(e,t){if(e&1&&x(0,`input`,22),e&2){let e=a();y(`kcClass`,n(3,H))(`value`,e.i18n.msgStr(`recovery-codes-action-complete`))(`disabled`,!e.toggleRecoveryCodesConfirmation())}}var q=(()=>{class n extends N{constructor(){super(),this.kcContext=E(j),this.i18n=E(M),this.loginResourceInjectorService=E(I),this.doUseDefaultCss=E(k),this.classes=E(A),this.displayRequiredFields=!1,this.displayInfo=!0,this.displayMessage=this.kcContext.messagesPerField.existsError(`password`),this.headerNode=O(`headerNode`),this.infoNode=O(`infoNode`),this.socialProvidersNode=O(`socialProvidersNode`),this.toggleRecoveryCodesConfirmation=i(!1),this.olRecoveryCodesListId=`kc-recovery-codes-list`}ngAfterViewInit(){this.loginResourceInjectorService.insertAdditionalScripts([{type:`text/javascript`,id:`${this.olRecoveryCodesListId}-script`,textContent:`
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
                `}])}static{this.ɵfac=function(e){return new(e||n)}}static{this.ɵcmp=b({type:n,selectors:[[`kc-login-recovery-authn-code-config`]],viewQuery:function(e,n){e&1&&t(n.headerNode,L,5)(n.infoNode,R,5)(n.socialProvidersNode,z,5),e&2&&l(3)},features:[s([{provide:N,useExisting:v(()=>n)}]),p],decls:36,vars:19,consts:[[`headerNode`,``],[`aria-label`,`Warning alert`,1,`pf-c-alert`,`pf-m-warning`,`pf-m-inline`,3,`kcClass`],[1,`pf-c-alert__icon`],[`aria-hidden`,`true`,1,`pficon-warning-triangle-o`],[1,`pf-c-alert__title`],[1,`pf-screen-reader`],[1,`pf-c-alert__description`],[3,`id`,`kcClass`],[3,`kcClass`],[`id`,`printRecoveryCodes`,`type`,`button`,1,`pf-c-button`,`pf-m-link`],[`aria-hidden`,`true`,1,`pficon-print`],[`id`,`downloadRecoveryCodes`,`type`,`button`,1,`pf-c-button`,`pf-m-link`],[`aria-hidden`,`true`,1,`pficon-save`],[`id`,`copyRecoveryCodes`,`type`,`button`,1,`pf-c-button`,`pf-m-link`],[`aria-hidden`,`true`,1,`pficon-blueprint`],[1,`checkbox`,3,`kcClass`],[`for`,`kcRecoveryCodesConfirmationCheck`],[`type`,`checkbox`,`id`,`kcRecoveryCodesConfirmationCheck`,`name`,`kcRecoveryCodesConfirmationCheck`,3,`change`,`kcClass`,`checked`],[`id`,`kc-recovery-codes-settings-form`,`method`,`post`,3,`action`,`kcClass`],[`type`,`hidden`,`name`,`generatedRecoveryAuthnCodes`,3,`value`],[`type`,`hidden`,`name`,`generatedAt`,3,`value`],[`type`,`hidden`,`id`,`userLabel`,`name`,`userLabel`,3,`value`],[`type`,`submit`,`id`,`saveRecoveryAuthnCodesBtn`,3,`kcClass`,`value`,`disabled`],[`type`,`submit`,`id`,`cancelRecoveryAuthnCodesBtn`,`name`,`cancel-aia`,`value`,`true`,3,`kcClass`]],template:function(t,n){if(t&1&&(c(0,U,1,1,`ng-template`,null,0,C),w(2,`div`,1)(3,`div`,2),x(4,`i`,3),_(),w(5,`h4`,4)(6,`span`,5),o(7,`Warning alert:`),_(),o(8),_(),w(9,`div`,6)(10,`p`),o(11),_()()(),w(12,`ol`,7),D(13,W,4,4,`li`,null,r),_(),w(15,`div`,8)(16,`button`,9),x(17,`i`,10),o(18),_(),w(19,`button`,11),x(20,`i`,12),o(21),_(),w(22,`button`,13),x(23,`i`,14),o(24),_()(),w(25,`div`,15)(26,`label`,16)(27,`input`,17),T(`change`,function(e){return n.toggleRecoveryCodesConfirmation.set(e.target.checked)}),_(),o(28),_()(),w(29,`form`,18),x(30,`input`,19)(31,`input`,20)(32,`input`,21)(33,`kc-logout-other-sessions`),e(34,G,3,7)(35,K,1,4,`input`,22),_()),t&2){let e=n.kcContext.recoveryAuthnCodesConfigBean,t=n.kcContext.isAppInitiatedAction;S(2),y(`kcClass`,`kcRecoveryCodesWarning`),S(6),m(` `,n.i18n.msgStr(`recovery-code-config-warning-title`),` `),S(3),h(n.i18n.msgStr(`recovery-code-config-warning-message`)),S(),y(`id`,n.olRecoveryCodesListId)(`kcClass`,`kcRecoveryCodesList`),S(),d(e.generatedRecoveryAuthnCodesList),S(2),y(`kcClass`,`kcRecoveryCodesActions`),S(3),m(` `,n.i18n.msgStr(`recovery-codes-print`),` `),S(3),m(` `,n.i18n.msgStr(`recovery-codes-download`),` `),S(3),m(` `,n.i18n.msgStr(`recovery-codes-copy`),` `),S(),y(`kcClass`,`kcFormOptionsClass`),S(2),y(`kcClass`,`kcCheckInputClass`)(`checked`,n.toggleRecoveryCodesConfirmation()),S(),m(` `,n.i18n.msgStr(`recovery-codes-confirmation-message`),` `),S(),y(`action`,n.kcContext.url.loginAction,f)(`kcClass`,`kcFormGroupClass`),S(),y(`value`,e.generatedRecoveryAuthnCodesAsString),S(),y(`value`,e.generatedAt),S(),y(`value`,n.i18n.msgStr(`recovery-codes-label-default`)),S(2),g(t?34:35)}},dependencies:[F,P],encapsulation:2,changeDetection:0})}}return n})();export{q as LoginRecoveryAuthnCodeConfigComponent};