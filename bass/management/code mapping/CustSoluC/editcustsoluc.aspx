<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editCustSoluC"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editCustSoluC.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Services<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Solutn Code<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Cust Solution Desc.</font>								
						
								
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<TBODY>
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Customer<font color="red"><b>*</b></font></span></td>
									<td vAlign="top"><asp:dropdownlist id="ddlcust" Runat="server" CssClass="fr2" DataTextField="customername" DataValueField="customerid"></asp:dropdownlist>
										&nbsp;
										<A href="javascript:GetUrl('../../cust/cust/editcustomer.aspx?flg=3&amp;su=')"><IMG alt="Add New Customer" src="../../../images/new.gif" border="0"></A>
										<asp:requiredfieldvalidator id="rfvddlswitch" Runat="server" CssClass="normalTextSmaller" Display="Dynamic"
											ErrorMessage="Please select Customer " ControlToValidate="ddlcust"></asp:requiredfieldvalidator><asp:RangeValidator ID="rvcust" ControlToValidate="ddlcust" CssClass="normaltextsmaller" Display="Dynamic"
											EnableClientScript="True" ErrorMessage="Please Select Customer" MaximumValue="9999999" MinimumValue="1" Runat="server" Type="Integer"></asp:RangeValidator>
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Customer 
											Solution Code <font color="red"><b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtSolutioncode" Runat="server" CssClass="fr2" MaxLength="10"></asp:textbox><asp:requiredfieldvalidator id="Rfvsolutioncode" Runat="server" Display="Dynamic" ErrorMessage="Please enter Customer Solution Code"
											ControlToValidate="txtSolutioncode" CssClass="normalTextSmaller"></asp:requiredfieldvalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Customer 
											Solution Name <font color="red"><b>*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtSolution" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:requiredfieldvalidator id="rfvSolution" Runat="server" Display="Dynamic" ErrorMessage="Please enter Customer Solution name"
											ControlToValidate="txtSolution" CssClass="normalTextSmaller"></asp:requiredfieldvalidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" MaxLength="400" CssClass="fr2" TextMode="MultiLine"
											Rows='4' Width='320'></asp:textbox></td>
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
												<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
												<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
														Accesskey="e"></td>
												<td vAlign="top" align="left" width="10%"><input id="btnclose" runat=server  type="button" value="Cancel" accesskey="c">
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
							</TBODY>
						</table>
					</asp:Content>