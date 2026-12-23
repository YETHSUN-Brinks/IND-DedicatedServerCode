<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editcommodity"   MasterPageFile ="~/MPBASSMain.master" CodeFile="editcommodity.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Stop<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Commodity</font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


  				<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
							  <td width="25%">
							     <asp:Label CssClass = "normaltextsmallerbold" Runat=server text = "Commodity" id=Label1></asp:Label>
					             <font class="normaltextsmallerbold" color=red>*</font>
							  </td>
							   <td>
									<asp:TextBox Runat=server CssClass = "fr2" ID="txtcommodity"></asp:TextBox>
									<asp:RequiredFieldValidator Runat=server ControlToValidate = "txtcommodity" ErrorMessage = "Please Enter some Commodity" CssClass="normaltextsmallerbold"></asp:RequiredFieldValidator>
							   </td>
							</tr>
						     <tr>
								<td>
								   <asp:Label Runat=server CssClass = "normaltextsmallerbold" text ="Remarks" id=Label2></asp:Label>
								</td>
								<td bgColor="#eeeeee">
								   <asp:TextBox Runat=server ID = "txtremarks" TextMode=MultiLine CssClass="fr2" Width="320" Rows=4></asp:TextBox>
								  </td>	 
						     </tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Added By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
							</tr>
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Added On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
							</tr>
						
							<tr>
								<td>
								 
								</td>
								<td>
									<asp:Button Runat=server Text ='Submit' ID ="btnsubmit"></asp:Button>&nbsp;&nbsp;
									<asp:Button Runat=server Text = "Submit Exit" ID ="btnsubmitexit"></asp:Button>&nbsp;&nbsp;
									<asp:Button Runat=server Text = 'Cancel' ID = "btncancel" CausesValidation=False></asp:Button>
								 </td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
								 are required fields</span>&nbsp;</td>
							</tr>
							<tr>
								<td align="center" width="100%" colSpan="2"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
							</tr>
						</table>
					
</asp:Content>