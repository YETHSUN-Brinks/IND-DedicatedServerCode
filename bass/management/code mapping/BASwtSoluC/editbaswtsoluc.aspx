<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editBASwtSoluC"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editBASwtSoluC.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Services<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Soln Code<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit BAIPLSwitch Soln Integtn</font>								
						
								
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<TBODY>
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Switch<font color="red"><b>*</b></font></span></td>
									<td vAlign="top"><asp:dropdownlist id="ddlswitch" Runat="server" CssClass="fr2" DataTextField="networkname" DataValueField="networkid"
											AutoPostBack="True"></asp:dropdownlist>
										&nbsp;<A href="javascript:GetUrl('../../switch/switch/editnetwork.aspx?flg=3&amp;su=')"><IMG alt="Add New Switch" src="../../../images/new.gif" border="0"></A>
										<asp:requiredfieldvalidator id="rfvddlswitch" Runat="server" CssClass="normalTextSmaller" Display="Dynamic"
											ErrorMessage="Please select Switch " ControlToValidate="ddlswitch"></asp:requiredfieldvalidator><asp:RangeValidator ID="rvswitch" ControlToValidate="ddlswitch" CssClass="normaltextsmaller" Display="Dynamic"
											EnableClientScript="True" ErrorMessage="Please Select Switch" MaximumValue="9999999" MinimumValue="1" Runat="server" Type="Integer"></asp:RangeValidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Switch 
											Solution Code <font color="red"><b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlSwtSolC" Runat="server" CssClass="fr2" DataTextField="solution" DataValueField="networksolutionid"></asp:dropdownlist>
										&nbsp;
										<A href="javascript:GetUrl('../../code mapping/SwtSoluC/editswtsoluc.aspx?flg=3&amp;su=')"><IMG alt="Add New Switch Solution Code" src="../../../images/new.gif" border="0"></A>
										<asp:requiredfieldvalidator id="Requiredfieldvalidator2" Runat="server" CssClass="normalTextSmaller" Display="Dynamic"
											ErrorMessage="Please select Switch Solution Code" ControlToValidate="ddlSwtSolC"></asp:requiredfieldvalidator><asp:RangeValidator ID="rvssc" ControlToValidate="ddlSwtSolC" CssClass="normaltextsmaller" Display="Dynamic"
											EnableClientScript="True" ErrorMessage="Please Select Switch Solution Code" MaximumValue="9999999" MinimumValue="1" Runat="server" Type="Integer"></asp:RangeValidator></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">BA 
											Solution Code<font color="red"><b>*</b></font></span>
									</td>
									<td vAlign="top"><asp:dropdownlist id="ddlBASolC" Runat="server" CssClass="fr2" DataTextField="solution" DataValueField="solutioncodeid"></asp:dropdownlist>
										&nbsp;<A href="javascript:GetUrl('../../servicecode/solutioncode/editsolutioncode.aspx?flg=3&amp;su=')"><IMG alt="Add New Switch" src="../../../images/new.gif" border="0"></A>
										<asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmaller" Display="Dynamic"
											ErrorMessage="Please select BA Switch Solution Code" ControlToValidate="ddlBASolC"></asp:requiredfieldvalidator><asp:RangeValidator ID="rvbac" ControlToValidate="ddlBASolC" CssClass="normaltextsmaller" Display="Dynamic"
											EnableClientScript="True" ErrorMessage="Please Select BA Solution Code" MaximumValue="9999999" MinimumValue="1" Runat="server" Type="Integer"></asp:RangeValidator></td>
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
