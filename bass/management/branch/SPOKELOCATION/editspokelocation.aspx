<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="editspokelocation.aspx.vb" Inherits="BASS.editspokelocation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Branch&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Edit Spoke Location &nbsp;</font> </font></font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
	<script language=javascript>
		<!--
		function ValidationCheck(){
				var frm = document.forms[0];
				var vCount = 0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('cblcustomer') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					
					}
					
				if (vCount==0)
				{
					
					alert('Please Select atleast One Route')
					return false;
					
				}
					else
				{
					return true;
				}
				}
				//-->
		</script>

<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch
									<font color="red"> <b>*</b></font></span>
									</td>
									<td vAlign="top">
									<asp:dropdownlist id="ddlbranch" Runat="server" AutoPostBack="True" DataValueField="branchid" DataTextField="branchname"
											CssClass="fr2"></asp:dropdownlist>										
											<asp:rangevalidator id="Rngddlbranch" Runat="server" CssClass="normalTextSmaller" Type="integer" MaximumValue="999999"
											MinimumValue="1" ControlToValidate="ddlbranch" ErrorMessage="Please select Branch " Display="Dynamic"></asp:rangevalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%" style="height: 25px"><span class="normalTextSmallerBold"> 
											Spoke Location<font color="red"> <b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee" style="height: 25px">
										<asp:textbox id="txtSpokeLoc" Runat="server" CssClass="fr2" MaxLength="100"></asp:textbox>
										<asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmaller" Display="Dynamic"
											ErrorMessage="Please enter SpokeLocation" ControlToValidate="txtSpokeLoc"></asp:requiredfieldvalidator>
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top" colspan=2><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top" bgColor="#eeeeee" colspan=2><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
								</tr>
								<tr>
									<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
											ShowSummary="True" HeaderText="We have found following Errors" DisplayMode="BulletList"></asp:validationsummary></td>
								</tr>
								<%--<tr>
									<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" text="Please select Vendor Name"
												Visible="False"></asp:label></font></td>
								</tr>--%>
								<%--<tr>
									<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" text="Please select Product Name"
												Visible="False"></asp:label></font></td>
								</tr>--%>
								<tr>
									<td width="100%" colSpan="2">
										<table cellSpacing="2" cellPadding="3" width="100%" border="0">
											<tr>
												<td width="25%">&nbsp;</td>
												<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
												<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
														Accesskey="e"></td>
												<td vAlign="top" align="left" width="10%"><input accessKey="c" id="btnclose" runat="server" type="button" value="Cancel"></td>
												<td width="42%"></td>
												<td width="42%">&nbsp;</td>
											</tr>
										</table>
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

