<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editescalationgroup"  MasterPageFile ="~/MPBASSMain.master"CodeFile="editescalationgroup.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Escalation Master<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Escalation Group</font>
									
 </asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							
									<tr>
										<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch <font color="red">
													<b>*</b></font></span></td>
										<td vAlign="top"><asp:dropdownlist id="ddlbranch" Runat="server" AutoPostBack="True" CssClass="fr2" DataTextField="branchname"
												DataValueField="branchid"></asp:dropdownlist>&nbsp;<A href="javascript:GetUrl('../branch/editbranch.aspx?flg=3&amp;su=')"><IMG alt="Add New Branch" src="../../../images/new.gif" border="0"></A>
											<asp:rangevalidator id="Rngddlbranch" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlbranch"
												ErrorMessage="Please select branch " Display="Dynamic" Type="integer" MaximumValue="999999" MinimumValue="1"></asp:rangevalidator></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Level No.<font color="red"><b>*</b></font></span></td>
										<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="Ddllevelno" Runat="server" CssClass="fr2" DataTextField="escalationno" DataValueField="escalationid"></asp:dropdownlist>&nbsp;&nbsp;<asp:rangevalidator id="Rngddllevelno" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddllevelno"
												ErrorMessage="Please select level no. " Display="Dynamic" Type="integer" MaximumValue="999999" MinimumValue="1"></asp:rangevalidator></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Employee1 <font color="red">
													<b>*</b></font></span></td>
										<td vAlign="top"><asp:dropdownlist id="ddlemp1" Runat="server" CssClass="fr2" DataTextField="Fname" DataValueField="employeeid"></asp:dropdownlist>&nbsp;
											<asp:rangevalidator id="rngddlemp1" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlemp1"
												ErrorMessage="Please select employee1" Display="Dynamic" MaximumValue="9999999" MinimumValue="1"></asp:rangevalidator></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Employee2 <font color="red">
													<b>*</b></font></span></td>
										<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlemp2" Runat="server" CssClass="fr2" DataTextField="Fname" DataValueField="employeeid"></asp:dropdownlist>&nbsp;
											<asp:rangevalidator id="Rngddlemp2" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlemp2"
												ErrorMessage="Please select employee2" Display="Dynamic" MaximumValue="9999999" MinimumValue="1"></asp:rangevalidator></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Employee3 <font color="red">
													<b>*</b></font></span></td>
										<td vAlign="top"><asp:dropdownlist id="ddlemp3" Runat="server" CssClass="fr2" DataTextField="Fname" DataValueField="employeeid"></asp:dropdownlist>&nbsp;
											<asp:rangevalidator id="Rngddlemp3" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlemp3"
												ErrorMessage="Please select employee3" Display="Dynamic" MaximumValue="9999999" MinimumValue="1"></asp:rangevalidator></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Employee4 <font color="red">
													<b>*</b></font></span></td>
										<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlemp4" Runat="server" CssClass="fr2" DataTextField="Fname" DataValueField="employeeid"></asp:dropdownlist>&nbsp;
											<asp:rangevalidator id="Rngddlemp4" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlemp4"
												ErrorMessage="Please select employee4" Display="Dynamic" MaximumValue="9999999" MinimumValue="1"></asp:rangevalidator></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
										<td vAlign="top"><asp:textbox id="txtremarks" Runat="server" MaxLength="400" CssClass="fr2" Rows='4' Width='320'
												TextMode="MultiLine"></asp:textbox></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Added By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
										<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server" Width="64px">Added On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
										<td vAlign="top"><asp:textbox id="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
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
													<td width="25%">&nbsp;</td>
													<td vAlign="top" align="left" width="8%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server"></td>
													<td vAlign="top" align="left" width="15%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
															runat="server"></td>
													<td vAlign="top" align="left" width="10%"><input accessKey="c" id="btnclose" runat="server" type="button" value="Cancel">
													<td width="42%">&nbsp;</td>
												</tr>
											</table>
										</td>
									</tr>
									<tr>
										<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
									</tr>
									<tr>
										<td vAlign="top" colSpan="2" height="215"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
												are required fields</span>&nbsp;</td>
									</tr>
									<tr>
										<td vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
									</tr>
								</TBODY>
							</table>
						</asp:Content>
