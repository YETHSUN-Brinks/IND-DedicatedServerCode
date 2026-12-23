<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PopMessageControl.ascx.cs" Inherits="Controls_PopMessageControl" %>

<%--<script type="text/javascript" language="javascript">
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        if (args.get_error() != undefined) {
            args.set_errorHandled(true);
        }
    }
</script>--%>

<script type="text/javascript" language="javascript">

    var dialog;
    function showMessageDialog(popid) {

        dialog = $("#"+popid);

      
        //build up the title bar
        var xTitle = '<table cellpadding="2" cellspacing="0" width="100%">' +
                        '<tr>' +
                            '<td vAlign="middle" style="width: 30px;">' +
                               '<%=ImageHTML %>'+
                            '</td>' +
                            '<td style="font-size: small;" vAlign="middle">' +
                             '<%=Title %>' +
                            '</td>' +
                        '</tr>' + 
                    '</table>';
            
        dialog.dialog({ minWidth: <%=Width %>,
            minHeight: <%=Height %>,
            draggable: true,
            resizable: false,
            modal: true,
            title: xTitle             
            });
        
        //decide which type of action we want to take when the user clicks the OK button
        var buttonSet = '<%=PopupButtonSet %>';
        switch (buttonSet)
        {
            case 'Ok': // display 'ok': just close the modal dialog 
            dialog.dialog('option' , 'buttons' , { "Ok": function () { $(this).dialog("close"); } } ); 
            break;

            case 'Close': //display 'close': just close the modal dialog
            dialog.dialog('option' , 'buttons' , { "Close": function () { $(this).dialog("close"); } } ); 
            break;

            case 'OkPostback': //display 'ok': invoke a post back
            dialog.dialog('option' , 'buttons' , { "Ok": function () { __doPostBack("<%=btnDialogCloser.UniqueID %>", ""); } } );
            break;

            case 'OkPostbackClose': //display 'ok' and 'close': 'ok' will invoke a post back
            dialog.dialog('option' , 'buttons' , { "Ok": function () { __doPostBack("<%=btnDialogCloser.UniqueID %>", ""); }, "Close": function () { $(this).dialog("close"); } } ); 
            break;                
        }            

        //append the dialog back onto the FORM
        dialog.parent().appendTo($("form:first"));      

        //get focus - IE seems to have issues below version 9
        $(".ui-dialog:visible:last :tabbable:first").focus();      

    }

    function closeMessageDialog(popid) {
        dialog = $("#"+popid);
        if (dialog != null)
        {  
           dialog.dialog("close");
        }
    }

</script>
<div id="messageDialog" style="display: none;" runat="server" clientidmode="Static" >      
    <div>       
        <asp:Panel runat="server" ID="TabsContainer" />
        <%--<asp:UpdatePanel ID="updPopupMessage" runat="server">
            <ContentTemplate>--%>
                <%--You can place what ever you want into the below Panel once you drop this control on your HTML page--%>
                <asp:Panel runat="server" ID="ContentContainer"></asp:Panel>

                <asp:Button Style="display: none;" runat="server" OnClick="btnDialogCloser_Click"
                    ID="btnDialogCloser" />
                <asp:Button Style="display: none;" runat="server" OnClick="btnDialogLoader_Click"
                    ID="btnDialogLoader" />
          <%--  </ContentTemplate>
        </asp:UpdatePanel>      
--%>
    </div>
</div>
