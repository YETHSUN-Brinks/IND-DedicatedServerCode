<%@ Reference Control="~/usercontrols/pagecount.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editcustomer" MasterPageFile ="~/MPBASSMain.master" CodeFile="editcustomer.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
	<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Service Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Serv CustDetails</font> 
                								
							
						
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Customer 
											Code <font color="red"><b>*</b></font></span></td>
									<td vAlign="top"><asp:textbox id="txtcustomercode" Runat="server" CssClass="fr2" MaxLength="10"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" Display="Dynamic" cssclass="normalTextSmaller"
											ErrorMessage="Please Enter Bank Code." ControlToValidate="txtcustomercode"></asp:requiredfieldvalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Customer 
											Name <font color="red"><b>*</b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtcustomername" Runat="server" CssClass="fr2" MaxLength="150"></asp:textbox><asp:requiredfieldvalidator id="rfvcustomer" Runat="server" Display="Dynamic" cssclass="normalTextSmaller" ErrorMessage="Please Enter Bank Name."
											ControlToValidate="txtcustomername"></asp:requiredfieldvalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Address <font color="red">
												<b>*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtaddress" Runat="server" CssClass="fr2" MaxLength="50" Width="320" Rows="4"
											TextMode="MultiLine"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator2" Runat="server" Display="Dynamic" cssclass="normalTextSmaller"
											ErrorMessage="Please enter Bank Address." ControlToValidate="txtaddress"></asp:requiredfieldvalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">City<font color="red"><b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlcityname" Runat="server" CssClass="fr2" DataTextField="cityname" DataValueField="cityid"></asp:dropdownlist><asp:rangevalidator id="rvcityname" Runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select city"
											ControlToValidate="ddlcityname" MinimumValue="1" MaximumValue="999999"></asp:rangevalidator>&nbsp;
										<A href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')"><IMG alt="Add New City" src="../../../images/new.gif" border="0"></A>
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Pin Code <font color="red">
												<b></b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtpincode" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Telephone 
											No. <font color="red"><b></b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txttelephone" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Fax No. <font color="red">
												<b></b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtfaxno" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Email Id. <font color="red">
												<b></b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtemail" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:regularexpressionvalidator id="Rgemailid" Runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper emailid"
											ControlToValidate="txtemail" ValidationExpression="\S+@\S+\.\S+"></asp:regularexpressionvalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Status <font color="red">
												<b>*</b></font></span></td>
									<td vAlign="top"><asp:dropdownlist id="ddlstatus" Runat="server" CssClass="fr2" DataTextField="statusname" DataValueField="statusid"></asp:dropdownlist>&nbsp;
										<A href="javascript:GetUrl('../../general/status/editstatus.aspx?flg=3&amp;su=')"><IMG alt="Add New Status" src="../../../images/new.gif" border="0"></A>
										<asp:rangevalidator id="rvddlstatus" runat="server" Display="Dynamic" cssclass="normalTextSmaller" ErrorMessage="Please Select Status."
											ControlToValidate="ddlstatus" MinimumValue="1" MaximumValue="9999999"></asp:rangevalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
									<td vAlign="top"><asp:textbox id="txtremarks" Runat="server" CssClass="fr2" MaxLength="500" Width="320" Rows="4"
											TextMode="MultiLine"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
								</tr>
								<tr>
									<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
											ShowSummary="True" HeaderText="We have found following Errors" DisplayMode="BulletList"></asp:validationsummary></td>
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
												<td width="25%"></td>
												<td vAlign="top" align="left" width="8%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server"></td>
												<td vAlign="top" align="left" width="15%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
														runat="server"></td>
												<td vAlign="top" align="left" width="10%"><input id="btnclose" accessKey="c" type="button" value="Cancel" runat="server"></td>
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
					
			</TABLE>
	                           </asp:Content>
		