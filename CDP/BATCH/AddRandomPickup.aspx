<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AddRandomPickup.aspx.vb"  MasterPageFile="~/MPBASSMain.master" Inherits="BASS.AddRandomPickup" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;E-CDP
            <img alt="" hspace="0" src="../images/arrow1.gif"
                border="0">&nbsp;Add Random Pickup&nbsp;
            
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">

    
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
													
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="30%">Branch Name</td>
											<td class="smlheading" valign="top" width="30%">Service Customer</td>
											<td class="smlheading" valign="top" width="15%">From Date</td>
											<td class="smlheading" valign="top" width="15%">To date </td>
											
											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Runat="server"   Width =98% CssClass="fr2" >
											<asp:ListItem>--Select--</asp:ListItem>
											<asp:ListItem>Andheri</asp:ListItem>
											<asp:ListItem>Appejay</asp:ListItem>
											<asp:ListItem>Banglore</asp:ListItem>
											<asp:ListItem>Boisar</asp:ListItem>
											<asp:ListItem>CalCutta</asp:ListItem>
											<asp:ListItem>Delhi</asp:ListItem>
											
											</asp:dropdownlist>
											</td> 
											<td valign="top">
											<asp:dropdownlist ID="ddlcustname" Runat="server" Width =98% CssClass="fr2" >
											<asp:ListItem >--Select--</asp:ListItem>
											<asp:ListItem >ABN AMRO Bank</asp:ListItem>
											<asp:ListItem >Bank of India</asp:ListItem>
											<asp:ListItem >Bank of Maharashtra</asp:ListItem>
											<asp:ListItem >Central Bank</asp:ListItem>
											</asp:dropdownlist>
											</td>
											<td valign="top">
											<asp:TextBox ID="txtstopid" Runat="server"  CssClass="fr2"  Width =75px MaxLength ="10" Text ="13/02/2008">	</asp:TextBox>											
											</td> 
											<td valign="top">
											<asp:TextBox ID="txtcuststopid" Runat="server"  Width =75px CssClass="fr2" MaxLength ="10" Text ="13/02/2008">	</asp:TextBox>											
											</td>
											
											
											
											<td>
												<asp:ImageButton Runat=server ID="ibsearch"  ImageUrl="../images/search1.gif" AlternateText="Search" AccessKey ="s"></asp:ImageButton>
											</td>
										</tr>
									</table>
								</td>
							
							<tr>
								<td height="1" colspan="2" valign="top" bgcolor="#ffffff"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" bgcolor="#000000" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							
							<tr>
								<td align=left  height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
									<table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td valign="top" bgcolor="#ffffff" colspan="6" height="1">
                <img height="0" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0"></td>
        </tr>
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="6">
                <asp:Label ID="lbltitle" runat="server" Text="All pick ups which are not included "></asp:Label>
            </td>                
        </tr>
         <tr>
            <td valign="top" bgcolor="#ffffff" height="2" colspan="6">
                <img height="0" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0"></td>
         </tr>         
         
          <tr   bgcolor="#eeeeee" Class="grid-header">
          
            <td Class="grid-header">
                <asp:Label runat="server"  ID="lblbr" Text="Branch"></asp:Label>
            </td>
            <td Class="grid-header">
                <asp:Label runat="server"  ID="Label2" Text="Service Customer"></asp:Label>
            </td>
           
            <td Class="grid-header">
                <asp:Label runat="server" ID="lblsf" Text="Stop name"></asp:Label>
            </td>
            <td Class="grid-header">
                <asp:Label runat="server"  ID="lblfailed" Text="Pickup Date"></asp:Label>
            </td>
             <td Class="grid-header">
                <asp:Label runat="server" ID="Label1" Text="Account No"></asp:Label>
            </td>
             <td Class="grid-header">
                	<asp:Label runat=server ID=ljjk Text ="Batch No"></asp:Label>
            </td>
        </tr>
         
        
        
        <tr>
           <td>
                <asp:Label runat="server"  CssClass="normalTextSmaller" ID="Label3" Text="Andheri"></asp:Label>
            </td>
            <td >
                <asp:Label runat="server"  CssClass="normalTextSmaller" ID="Label4" Text="ABN AMRO Bank"></asp:Label>
            </td>
           
            <td >
                <asp:Label runat="server" CssClass="normalTextSmaller" ID="Label6" Text="ICICI003"></asp:Label>
            </td>
            <td >
                <asp:Label runat="server" CssClass="normalTextSmaller"  ID="Label7" Text="12/12/2006"></asp:Label>
            </td>
             <td >
                <asp:Label runat="server" CssClass="normalTextSmaller" ID="Label8" Text="400876752"></asp:Label>
            </td> 
             <td >
                	<asp:DropDownList ID=ddl2 runat =server >
											<asp:ListItem >--Select--</asp:ListItem>
											<asp:ListItem >Batch1</asp:ListItem>
											<asp:ListItem >Batch2</asp:ListItem>
											<asp:ListItem >Batch3</asp:ListItem>
											<asp:ListItem >Batch4</asp:ListItem>
											
											</asp:DropDownList>
            </td>    
        </tr>
        
          <tr>
           <td>
                <asp:Label runat="server"  CssClass="normalTextSmaller" ID="Label9" Text="Andheri"></asp:Label>
            </td>
            <td >
                <asp:Label runat="server"  CssClass="normalTextSmaller" ID="Label10" Text="Central Bank"></asp:Label>
            </td>
           
            <td >
                <asp:Label runat="server" CssClass="normalTextSmaller" ID="Label12" Text="CEB0986"></asp:Label>
            </td>
            <td >
                <asp:Label runat="server" CssClass="normalTextSmaller"  ID="Label13" Text="01/01/2007"></asp:Label>
            </td>
             <td >
                <asp:Label runat="server" CssClass="normalTextSmaller" ID="Label14" Text="46546565"></asp:Label>
            </td>
             <td >
                	<asp:DropDownList ID=DropDownList1 runat =server >
											<asp:ListItem >--Select--</asp:ListItem>
											<asp:ListItem >Batch1</asp:ListItem>
											<asp:ListItem >Batch2</asp:ListItem>
											<asp:ListItem >Batch3</asp:ListItem>
											<asp:ListItem >Batch4</asp:ListItem>
											
											</asp:DropDownList>
            </td>     
        </tr>
          <tr>
           <td>
                <asp:Label runat="server"  CssClass="normalTextSmaller" ID="Label15" Text="APPEJAY"></asp:Label>
            </td>
            <td >
                <asp:Label runat="server"  CssClass="normalTextSmaller" ID="Label16" Text="Bank of India"></asp:Label>
            </td>
           
            <td >
                <asp:Label runat="server" CssClass="normalTextSmaller" ID="Label18" Text="BOI765765"></asp:Label>
            </td>
            <td >
                <asp:Label runat="server" CssClass="normalTextSmaller"  ID="Label19" Text="31/10/2006"></asp:Label>
            </td>
             <td >
                <asp:Label runat="server" CssClass="normalTextSmaller" ID="Label20" Text="98745133"></asp:Label>
            </td>
             <td >
                	<asp:DropDownList ID=DropDownList2 runat =server >
											<asp:ListItem >--Select--</asp:ListItem>
											<asp:ListItem >Batch1</asp:ListItem>
											<asp:ListItem >Batch2</asp:ListItem>
											<asp:ListItem >Batch3</asp:ListItem>
											<asp:ListItem >Batch4</asp:ListItem>
											
											</asp:DropDownList>
            </td>     
        </tr>
          <tr>
           <td>
                <asp:Label runat="server"  CssClass="normalTextSmaller" ID="Label21" Text="Banglore"></asp:Label>
            </td>
            <td >
                <asp:Label runat="server"  CssClass="normalTextSmaller" ID="Label22" Text="Bank Of Maharashtra"></asp:Label>
            </td>
          
            <td >
                <asp:Label runat="server" CssClass="normalTextSmaller" ID="Label24" Text="BOM687687"></asp:Label>
            </td>
            <td >
                <asp:Label runat="server" CssClass="normalTextSmaller"  ID="Label25" Text="06/10/2006"></asp:Label>
            </td>
             <td >
                <asp:Label runat="server" CssClass="normalTextSmaller" ID="Label26" Text="400876752"></asp:Label>
            </td> 
             <td >
                	<asp:DropDownList ID=DropDownList3 runat =server >
											<asp:ListItem >--Select--</asp:ListItem>
											<asp:ListItem >Batch1</asp:ListItem>
											<asp:ListItem >Batch2</asp:ListItem>
											<asp:ListItem >Batch3</asp:ListItem>
											<asp:ListItem >Batch4</asp:ListItem>
											
											</asp:DropDownList>
            </td>    
        </tr></table> 
       	</td>
		</tr>
		  <tr>
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" colspan="5">
                            &nbsp;</td>
                        <td width="60%">
                            <BA:PagePosition id="PagePosition" visible=True runat=server />
                        </td>
                       
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                    <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
							<td  align =center valign=top colspan=3 >
							<input  id="Button1" type=button   value="Add Stops To Batch" accesskey="c"/>
							 <input  id="btnclose" type=button   value="Close" accesskey="c" onclick="javascript:window.close();"/>
							</td>
							</tr>
						</table>

  </asp:Content> 