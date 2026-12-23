<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ErrorPage.aspx.vb" Inherits="Common_ErrorPage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
            <table width="100%">
            <tr style="background-color:#22438d">                         
                <td style="padding-top:10px;padding-bottom:10px;" colspan="3">    
                        <table width="100%">
                            <tr>
                                <td style="width:15%">
                                    <img src="Images/logo.gif" alt="Brinks"/>                                
                                </td>
                                <td style="width:85%;padding-left:200px">
                                    <asp:Label ID="lblHead" runat="server" Font-Size="25" ForeColor="White" Text="BRINKS INDIA PVT LTD" Font-Bold="True" 
                            Font-Names="Times New Roman"></asp:Label>      
                                </td>
                            </tr>
                        </table>
                </td>                
            </tr>
            <tr>
                <td style="width:20%">                    
                </td>
                <td style="width:60%">
                    <%--<h3 style="color:Red">URL is incorrect. Please try Again...!</h3>--%>
                    <br />
                    <asp:Label ID="Label1" runat="server" Font-Size="15" Font-Bold="true" ForeColor="Red" Text="URL is incorrect. Please try Again...!"  
                            Font-Names="Times New Roman"></asp:Label>  
                </td>
                <td style="width:20%">                    
                </td>
            </tr>
        </table>        

    </div>
    </form>
</body>
</html>
