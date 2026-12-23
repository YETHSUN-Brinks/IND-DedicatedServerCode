<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rsCheckVerifyVideoOnRoute.aspx.vb"
    Inherits="BASS.rsCheckVerifyVideoOnRoute" MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
     <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0">
                <asp:Label ID="lbltitle" runat="server">Video Verification Pending</asp:Label></td>
        </tr> 
        <tr>
            <td height="50">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td> 
                You will not be able to close route , because you have not reviewed atm video recording. 
                Please review maximum atm video recording to close route.
            </td>
        </tr>
        <tr style="visibility:hidden"> 
            <td align="left" height="200" valign="top" colspan="3" bgcolor="#ffffff" class="tableHeaderText" width="100%">
               <table width="100%" >
                   <tr>
                       <td width ="30%">Total Atm On Route</td>
                       <td width ="5%">:</td>
                       <td width ="65%"><asp:Label ID="lblrouteAtmCount" runat="server"></asp:Label></td>
                   </tr>
                   <tr>
                       <td width ="30%">No. of Video Captured on Route</td>
                       <td width ="5%">:</td>
                       <td width ="65%"><asp:Label ID="lblnoofVideo" runat="server"></asp:Label></td>
                   </tr>
                   <tr>
                       <td width ="30%">No. of Video Verified</td>
                       <td width ="5%">:</td>
                       <td width ="65%"><asp:Label ID="lblverifyvideocount" runat="server"></asp:Label></td>
                   </tr>
                   <tr>
                       <td width ="30%">Minimum Video Count</td>
                       <td width ="5%">:</td>
                       <td width ="65%"><asp:Label ID="lblminimumVideoCount" runat="server"></asp:Label></td>
                   </tr>
                   <tr>
                       <td width ="30%">Video Count to be Verified</td>
                       <td width ="5%">:</td>
                       <td width ="65%"><asp:Label ID="lblvideocounttobeVerified" runat="server"></asp:Label></td>
                   </tr>
               </table>
            </td>
        </tr>
        <tr style="visibility:hidden">
            <td>
                <asp:Label ID="LblText"  CssClass="normalTextSmaller" runat="server"  ForeColor="red" Text="Please verify pending Video. Please use below url to verify pending video." Font-Size="Medium"></asp:Label>
            </td>
        </tr>
        <tr style="visibility:hidden">
            <td>
                <asp:Label ID="lblurl"  CssClass="normalTextSmaller" runat="server"  Text="URL : " Font-Size="Medium"></asp:Label>
                <asp:HyperLink id="hlURL" runat="server"  ></asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button ID="CmdBack" Text="Back" OnClientClick="javascript:window.history.back(1); return false;" runat="server" />
            </td>
        </tr>
    </table>
</asp:Content>
