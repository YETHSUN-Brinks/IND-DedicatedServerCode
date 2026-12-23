<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editnetwork"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editnetwork.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Stop<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Switch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Switch Details</font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Billing Customer/ Switch 
										Code <font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top"><asp:textbox id="txtnetworkcode" Runat="server" MaxLength="10" CssClass="fr2"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtnetworkcode"
										ErrorMessage="Please enter network code" Display="Dynamic"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Billing Customer /Switch 
										Name <font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtnetworkname" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox><asp:requiredfieldvalidator id="rfvnetwork" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtnetworkname"
										ErrorMessage="Please enter network name" Display="Dynamic"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Address</span></td>
								<td vAlign="top"><asp:textbox id="txtaddress" Runat="server" MaxLength="100" CssClass="fr2" Rows='4' Width='320'
										TextMode="MultiLine"></asp:textbox></td>
							</tr>
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">City<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlcityname" Runat="server" CssClass="fr2" DataValueField="cityid" DataTextField="cityname"></asp:dropdownlist>
									&nbsp;<A href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')"><IMG alt="Add New City" src="../../../images/new.gif" border="0"></A>
									<asp:rangevalidator id="rvcityname" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlcityname"
										ErrorMessage="Please select city" Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Pincode</span></td>
								<td vAlign="top" ><asp:textbox id="txtpincode" Runat="server" MaxLength="6" CssClass="fr2"></asp:textbox>
									<asp:RangeValidator ID="rvpincode" Runat="server" ControlToValidate="txtpincode" CssClass="normalTextSmaller"
										ErrorMessage="Please enter proper Pin Code number" MinimumValue="110001" MaximumValue="999999" Type="Integer"></asp:RangeValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Telephone </span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txttelephone" Runat="server" MaxLength="25" CssClass="fr2"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Fax </span>
								</td>
								<td vAlign="top" ><asp:textbox id="txtfaxno" Runat="server" MaxLength="25" CssClass="fr2"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Email Id</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtemailid" Runat="server" MaxLength="200" CssClass="fr2"></asp:textbox><asp:regularexpressionvalidator id="revemailid" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtemailid"
										ErrorMessage="Please enter proper email Id" Display="Dynamic" ValidationExpression="\S+@\S+\.\S+"></asp:regularexpressionvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" ><asp:textbox id="txtremarks" Runat="server" MaxLength="500" CssClass="fr2" Rows='4' Width='320'
										TextMode="MultiLine"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" ><asp:textbox id="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
										HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary></td>
							</tr>
							<tr>
								<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"
											text="Please select Vendor Name"></asp:label></font></td>
							</tr>
							<tr>
								<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
											text="Please select Product Name"></asp:label></font></td>
							</tr>
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="25%"></td>
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
											</td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
													runat="server">
											<td vAlign="top" align="left" width="10%"><input id="btnclose" runat="server" accessKey="c" type="button" value="Cancel">
											</td>
											<td width="42%"></td>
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