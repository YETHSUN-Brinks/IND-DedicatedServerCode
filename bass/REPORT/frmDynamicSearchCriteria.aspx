<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDynamicSearchCriteria.aspx.vb" Inherits="frmDynamicSearchCriteria" MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
 <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Route Sheet<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Report List</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <script language ="javascript" >
    </script>
    <div>
    <table  width ="100%" cellspacing="1" cellpadding="1" border = "0">
    <tr>
    <td>
    <table width ="100%" cellspacing="1" cellpadding="1" border = "0">
     <tr>
    <td valign="top" align="left" width="189">
    <span class="normalTextSmallerBold"><label>View Report :</label></span>
    </td>
    <td align="left">
        <asp:DropDownList ID="ddlReportList" runat="server" AutoPostBack ="true"  Width="400px">
        </asp:DropDownList>
    </td>
    </tr>
    <tr >
    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
    <asp:Label ID="lbltitle" runat="server" ForeColor="white">Report Search Criteria </asp:Label></td>
    </tr>
   </table>
    </td>
    </tr>
    <tr>
    <td>
    <asp:placeholder id="phControl" Runat="server">
	</asp:placeholder>
    </td>
    </tr>
    <tr>
    <td>
    <table width ="100%" cellspacing="1" cellpadding="1" border = "0">
     <tr>
    <td align="left" width="189">
    </td>
    <td align="left">
        <asp:Button ID="btnS" runat="server" Text="Search" Width ="120px" CausesValidation ="true"  />&nbsp;&nbsp;
        <%--<asp:Button ID="btnExp2Excel" runat="server" Text="Export 2 Excel" Width ="120px" />&nbsp;&nbsp;--%>
        <asp:Button ID="btnExcel" runat="server" Text="Export to Excel" Width ="120px" />
    </td>
    </tr>
     </table>
    </td>
    </tr>
    <tr>
    <td>
    <div id="divReportGrid" runat="server" style="width:1200;height:450;overflow:auto">
    <%--<asp:placeholder id="phReportGrid" Runat="server">
	</asp:placeholder>--%>
	<asp:DataGrid ID="dgReport" runat="server" BackColor="White" BorderColor="#999999" 
            BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical">
        <FooterStyle BackColor="#CCCCCC" ForeColor="Black" Font-Size="X-Small"   />
        <SelectedItemStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" 
            Mode="NumericPages" />
        <AlternatingItemStyle BackColor="#DCDCDC" />
        <ItemStyle BackColor="#EEEEEE" ForeColor="Black" />
        <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" CssClass="grid-header"/>
        
	</asp:DataGrid> 
    </div>
    </td>
    </tr>
    </table> 
    </div>
</asp:Content>

