<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editnetworkcontact"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editNetworkContact.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Stop<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Switch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Switch Contact Details</font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Contact 
										Person <font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top"><asp:textbox id="txtContactperson" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmaller" Display="Dynamic"
										ErrorMessage="Please Enter Contact Person" ControlToValidate="txtContactperson"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Billing 
										Customer / Switch Name<font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="Ddlnetwork" Runat="server" CssClass="fr2" DataTextField="networkname" DataValueField="networkid"
										AutoPostBack="True"></asp:dropdownlist>&nbsp; <A href="javascript:GetUrl('../switch/editnetwork.aspx?flg=3&amp;su=')">
										<IMG alt="Add New Switch" src="../../../images/new.gif" border="0"></A>
									<asp:rangevalidator id="Rangevalidator1" Runat="server" CssClass="normalTextSmaller" Display="Dynamic"
										ErrorMessage="Please select network" ControlToValidate="ddlnetwork" MinimumValue="1" MaximumValue="999999"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Address1</span></td>
								<td vAlign="top"><asp:textbox id="txtaddress" Runat="server" CssClass="fr2" MaxLength="100" TextMode="MultiLine"
										Rows='4' Width='320'></asp:textbox></td>
							</tr>
							<tr>
								<td style="HEIGHT: 1px" vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">City<font color="red"><b>*</b></font></span></td>
								<td style="HEIGHT: 1px" vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlcityname" Runat="server" CssClass="fr2" DataTextField="cityname" DataValueField="cityid"></asp:dropdownlist>&nbsp;
									<A href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')"><IMG alt="Add New City" src="../../../images/new.gif" border="0"></A>
									<asp:rangevalidator id="rvcityname" Runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select city"
										ControlToValidate="ddlcityname" MinimumValue="1" MaximumValue="999999"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Pincode</span></td>
								<td vAlign="top" ><asp:textbox id="txtpincode" Runat="server" CssClass="fr2" MaxLength="6"></asp:textbox>
									<asp:RangeValidator ID="rvpincode" Runat="server" ControlToValidate="txtpincode" CssClass="normalTextSmaller"
										ErrorMessage="Please enter proper Pin Code number" MinimumValue="110001" MaximumValue="999999" Type="Integer"></asp:RangeValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Telephone </span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txttelephone" Runat="server" CssClass="fr2" MaxLength="25"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Mobile</span>
								</td>
								<td vAlign="top" ><asp:textbox id="TxtMobile" Runat="server" CssClass="fr2" MaxLength="25"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Fax </span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtfaxno" Runat="server" CssClass="fr2" MaxLength="25"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Email Id</span></td>
								<td vAlign="top" ><asp:textbox id="txtemailid" Runat="server" CssClass="fr2" MaxLength="200"></asp:textbox><asp:regularexpressionvalidator id="revemailid" Runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper email Id"
										ControlToValidate="txtemailid" ValidationExpression="\S+@\S+\.\S+"></asp:regularexpressionvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" CssClass="fr2" MaxLength="500" TextMode="MultiLine"
										Rows='4' Width='320'></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" ><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										ShowSummary="True" HeaderText="We have found following Errors" DisplayMode="BulletList"></asp:validationsummary></td>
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
											<td width="26%">&nbsp;</td>
											<td vAlign="top" align="right" width="10%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
											</td>
											<td vAlign="top" align="right" width="10%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
													runat="server">
											<td vAlign="top" align="left" width="10%"><input id="btnclose" accessKey="c" type="button" runat="server" value="Cancel">
											</td>
											<td>&nbsp;</td>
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