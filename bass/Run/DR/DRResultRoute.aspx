<%@ Page Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="DRResultRoute.aspx.vb" Inherits="Run_DR_DRResultRoute" title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
  <table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td valign="top" bgcolor="#ffffff" colspan="6" height="1">
                <img height="0" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0"></td>
        </tr>
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="7">
                <asp:Label ID="lbltitle" runat="server" Text="Result Of Routewise Daily Run Generation"></asp:Label>
            </td>                
        </tr>
         <tr>
            <td valign="top" bgcolor="#ffffff" height="2" colspan="7">
                <img height="0" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0"></td>
         </tr>
        <tr   bgcolor="#eeeeee" Class="grid-header">
            <td   >
                <asp:Label runat="server"  ID="lblbr" Text="Branch"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server"  ID="Label2" Text="Shift"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server"  ID="Label3" Text="Route No"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server"  ID="lblroute" Text="Total Route"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblsf" Text="Successfull"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server"  ID="lblfailed" Text="Failed"></asp:Label>
            </td>
             <td>
                <asp:Label runat="server" ID="Label1" Text="Remark/Error"></asp:Label>
            </td>
        </tr>
        
        
        <tr>
                <asp:PlaceHolder runat=server ID="plbranch"   ></asp:PlaceHolder> 
        </tr>
       
             
       
        <tr height=40>
            <td valign="top" align="center" colspan="7">
             
            </td>
        </tr>
         <tr>
            <td align="center" colspan="7">
                <input onclick="cancelme('drlist.aspx')" type="button" value="Close">
            </td>
        </tr>
    </table>

</asp:Content>

