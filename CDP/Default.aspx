<%@ Page Language="vb" AutoEventWireup="false"   Inherits="BASS._default"  CodeFile="default.aspx.vb"  MasterPageFile="~/MPBASSMain.master" %>
<asp:Content  runat=server ContentPlaceHolderID="CPH1"> </asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH2">
    <Table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td colspan=3>     &nbsp;</td>
        </tr>
        <tr>
            <th >
                WELCOME TO BRINKS e-CDP
                <asp:Label ID="lblip" runat=server></asp:Label>                
            </th>
        </tr>
       
        <tr>
            <td >
                &nbsp;</td>
        </tr>
         <tr valign=middle height="20px">
            <td   valign="middle" align="center">
             <asp:HyperLink  runat=server ID="hlcallstatus"   ForeColor="#0033ff" Font-Size=Larger Text="View Stop Status " NavigateUrl="~/CDPStatus.aspx"  ></asp:HyperLink>            
            &nbsp;</td>
        </tr>
       
    </Table>
</asp:Content>
