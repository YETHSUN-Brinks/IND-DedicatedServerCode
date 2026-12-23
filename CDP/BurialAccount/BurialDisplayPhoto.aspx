<%@ Page Language="VB" AutoEventWireup="false" CodeFile="BurialDisplayPhoto.aspx.vb"
    Inherits="BurialAccount_BurialDisplayPhoto" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Js/jquery-1.11.3.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#Image1.imgthumbnail").mousedown(function () {
                $(this).animate({ height: '500', width: '500' }, 500);
            });
            $("#Image1.imgthumbnail").mouseleave(function () {
                $(this).animate({ height: '150', width: '150' }, 500);
            });
        });    
    </script>
    <style type="text/css">
        .imgthumbnail
        {
            height: 150px;
            width: 150px;
        }
        .imgdiv
        {
            height: 349px;
            width: 334px;
            background-color: #FFF;
            margin: 0px auto;
            padding: 10px;
            border: solid 1px #D3CFCB;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <%--<div id="ladiv" style="height: 252px; width: 334px;">--%>
    <asp:DataList ID="dlBurialPhoto" runat="server" Width="100%" RepeatColumns="1" RepeatDirection="Vertical"
        HeaderStyle-BackColor="#eeeeee" EnableViewState="True" BorderStyle="None" ItemStyle-VerticalAlign="Top"
        Font-Names="verdana" BorderWidth="0 px" BorderColor="#ffffff">
        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
        <AlternatingItemStyle CssClass="grid-alternate-item" />
        <HeaderTemplate>
            Burial Photo</HeaderTemplate>
        <ItemStyle BackColor="White" ForeColor="Black" BorderWidth="2px" />
        <ItemTemplate>
            <table>
                <tr>
                    <td>
                        <image id="Image1" class="imgthumbnail" src='<%# Eval("PhotoPath").ToString().Replace("E:\Brinks Application\","http://localhost/image/").Replace("\","/") %>'> </image>
                    </td>
                    <td>
                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Billing Customer:</b>
                        <asp:Label ID="lblCName" style="vertical-align: top; font-size: smaller;" runat="server" Text='<%# Bind("billtocustomer") %>'></asp:Label>
                        <br />
                        <%--<b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Bank Account Name &
                            No:</b>--%>
                        <%--<asp:Label ID="lblName" runat="server" Text='<%# Bind("Title") %>'></asp:Label>--%>
                        <%--<br />--%>
                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Uploaded On:</b>
                        <asp:Label ID="lblUploadedOn" style="vertical-align: top; font-size: smaller;"  runat="server" Text=' <%# Bind("capturedon") %>'></asp:Label>
                        <br />
                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">DSB Stop:</b>
                        <asp:Label ID="lblCountry" style="vertical-align: top; font-size: smaller;" runat="server" Text='<%# Bind("stopname") %>'></asp:Label>
                        <br />
                        <%--<b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Deposit Amount:</b>
                        <asp:Label ID="lblCountry" runat="server" Text='<%# Bind("Country") %>'></asp:Label>
                        <br />--%>
                    </td>
                </tr>
            </table>
        </ItemTemplate>
    </asp:DataList>
    <%--</div>--%>
    </form>
</body>
</html>
