<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FrmDisplayImages.aspx.cs"
    Inherits="CBRRS_FrmDisplayImages" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <%--asp:listbox runat="server" >
        <asp:ListItem>
        
          <asp:Image ID="Image1" runat="server" Width="70%" />
        </asp:ListItem>
    </asp:listbox>--%>
    <asp:ListView   id="ListviewPhoto"  runat="server"   onitemdatabound="ListviewPhoto_ItemDataBound">
            <ItemTemplate>
           <%-- <asp:Label ID="lblremarks" runat="server" ></asp:Label>--%>
             <asp:Image ID="Image1" runat="server" Height="20%" Width="70%" />
             
            </ItemTemplate>
    </asp:ListView>
        
    </div>
    </form>
</body>
</html>
