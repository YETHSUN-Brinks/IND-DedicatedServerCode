<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editinvoicecustomer"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editinvoicecustomer.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Invoice Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Billing Cust </font> 
                								
								
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<TBODY>
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Invoice Customer 
											Name <font color="red"><b>*</b></font></span>
									</td> 
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtcustname" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator2" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtcustname"
											ErrorMessage="Please enter Customer name" Display="Dynamic"></asp:requiredfieldvalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Address <font color="red">
												<b>*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtcustaddress" Runat="server" CssClass="fr2" MaxLength="250" TextMode="MultiLine"
											Width="320" Rows="4"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtcustname"
											ErrorMessage="Please enter customer address" Display="Dynamic"></asp:requiredfieldvalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">City<font color="red"><b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlcityname" Runat="server" CssClass="fr2" DataValueField="cityid" DataTextField="cityname"></asp:dropdownlist>&nbsp;
										<A href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')"><IMG alt="Add New Branch" src="../../../images/new.gif" border="0"></A>
										<asp:rangevalidator id="rvcityname" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlcityname"
											ErrorMessage="Please select city" Display="Dynamic" MinimumValue="1" MaximumValue="999999"></asp:rangevalidator></td>
								</tr>
                                <tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Billing Customer<font color="red"><b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlbilltocustomer" Runat="server" CssClass="fr2" DataValueField="billtocustomerid" DataTextField="billtocustomer"></asp:dropdownlist>&nbsp;
										<asp:rangevalidator id="rvbilltocustomer" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlbilltocustomer"
											ErrorMessage="Please select billing customer" Display="Dynamic" MinimumValue="1" MaximumValue="999999"></asp:rangevalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Pincode</span></td>
									<td vAlign="top" ><asp:textbox id="txtpincode" Runat="server" CssClass="fr2" MaxLength="6"></asp:textbox><asp:rangevalidator id="rvpincode" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtpincode"
											ErrorMessage="Please enter proper Pincode" MinimumValue="100001" MaximumValue="999999" Type="Integer"></asp:rangevalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Telephone 
											No. <font color="red"><b></b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txttelephone" Runat="server" CssClass="fr2" MaxLength="20"></asp:textbox><!--asp:requiredfieldvalidator id="Requiredfieldvalidator5"  Display="Dynamic" ErrorMessage="Please enter pin code"
											ControlToValidate="txttelephone">*</asp:requiredfieldvalidator--></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Mobile 
											No. <font color="red"><b></b></font></span>
									</td>
									<td vAlign="top" ><asp:textbox id="txtmobileno" Runat="server" CssClass="fr2" MaxLength="20"></asp:textbox><!--asp:requiredfieldvalidator id="Requiredfieldvalidator7"  Display="Dynamic" ErrorMessage="Please enter pin code"
											ControlToValidate="txtmobileno">*</asp:requiredfieldvalidator--></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Fax No. <font color="red">
												<b></b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtfaxno" Runat="server" CssClass="fr2" MaxLength="20"></asp:textbox><!--asp:requiredfieldvalidator id="Requiredfieldvalidator6"  Display="Dynamic" ErrorMessage="Please enter fax no"
											ControlToValidate="txtfaxno">*</asp:requiredfieldvalidator--></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
									<td vAlign="top" ><asp:textbox id="txtremarks" Runat="server" CssClass="fr2" MaxLength="250" TextMode="MultiLine"
											Width="300px"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On </asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
								</tr>
								<tr>
									<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
											HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary></td>
								</tr>
								<tr>
									<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" text="Please select Vendor Name"
												Visible="False"></asp:label></font></td>
								</tr>
								<tr>
									<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" text="Please select Product Name"
												Visible="False"></asp:label></font></td>
								</tr>
								<tr>
									<td width="100%" colSpan="2">
										<table cellSpacing="2" cellPadding="3" width="100%" border="0">
											<tr>
												<td width="26.9%">&nbsp;</td>
												<td vAlign="top" align="right" width="10%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
												</td>
												<td vAlign="top" align="right" width="10%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
														runat="server">
												<td vAlign="top" align="left" width="10%"><input id="btnclose" accessKey="c" runat="server" type="button" value="Cancel"></td>
												<td width="43%">&nbsp;</td>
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
									<td vAlign="top" align="center" colSpan="2"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
								</tr>
							</TBODY>
						</table>
	</asp:Content>				