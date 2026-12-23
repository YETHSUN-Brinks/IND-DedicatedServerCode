<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editcustresponsezone"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editcustresponsezone.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Service Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Serv Resp Zone</font> 
                								
								
</asp:content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


	<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Response 
										Zone <font color="red"><b>*</b></font></span></td>
								<td vAlign="top"><asp:textbox id="txtzone" Runat="server" CssClass="fr2" ></asp:textbox></td>
							<tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Customer<font color="red">
											<b>*</b></font></span></td>
								<TD vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlcust" Runat="server" CssClass="fr2" DataTextField="customername" DataValueField="customerid"></asp:dropdownlist>&nbsp;
								<A href="javascript:GetUrl('../../cust/cust/editcustomer.aspx?flg=3&amp;su=')"><IMG alt="Add New Customer" src="../../../images/new.gif" border="0"></A>
									<asp:requiredfieldvalidator id="rfvcity" Runat="server" CssClass="normalTextSmallerBold" Display="Dynamic" ErrorMessage="Please select Customer name"
										ControlToValidate="ddlcust">*</asp:requiredfieldvalidator>&nbsp;&nbsp;&nbsp;&nbsp;<span class="normalTextSmallerBold">
										BAIPL<font color="red"> <b></b></font></span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
								</TD>
							</tr>
							<TR>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Dispatch 
										Time (Minutes) <font color="red"><b>*</b></font></span></td>
								<td vAlign="top">
								<asp:textbox id="txtdispatchtime" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>&nbsp;
								<asp:textbox id="txtbrinksdispatchtime" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>
								<asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" Display="Dynamic" CssClass = "normaltextsmallerbold" ErrorMessage="Please enter Dispatch time"
								ControlToValidate="txtdispatchtime"></asp:requiredfieldvalidator>
								<asp:RangeValidator Type=Integer Runat=server ControlToValidate = "txtdispatchtime" ErrorMessage="Enter Proper Value" CssClass = "normaltextsmallerbold" Display=Dynamic MinimumValue=1 MaximumValue=9999999></asp:RangeValidator>
								<asp:RangeValidator Runat=server ControlToValidate="txtbrinksdispatchtime" Type=Integer ErrorMessage="Enter Proper Value" CssClass = "normaltextsmallerbold" Display=Dynamic ID="Rangevalidator1" MinimumValue=1 MaximumValue=9999999></asp:RangeValidator>
								<asp:CompareValidator Runat=server CssClass="normaltextsmallerbold" ControlToValidate = "txtdispatchtime" ControlToCompare="txtbrinksdispatchtime" Type=Integer Operator=GreaterThan ErrorMessage="Enter Proper Value" Display=Dynamic></asp:CompareValidator>
								</td>
							</TR>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Arrival 
										Time(Minutes) <font color="red"><b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
								<asp:textbox id="txtarrivaltime" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>&nbsp;
								<asp:textbox id="txtbrinksarrivaltime" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>
								<asp:requiredfieldvalidator id="Requiredfieldvalidator3" Runat="server" Display="Dynamic" CssClass = "normaltextsmallerbold" ErrorMessage="Please enter Arrival time"
										ControlToValidate="txtarrivaltime"></asp:requiredfieldvalidator>
								<asp:RangeValidator Runat=server ControlToValidate = "txtarrivaltime" ErrorMessage="Enter Proper Value" CssClass = "normaltextsmallerbold" Display=Dynamic ID="Rangevalidator2" NAME="Rangevalidator2" MinimumValue=1 MaximumValue=9999999></asp:RangeValidator>
								<asp:RangeValidator Runat=server ControlToValidate = "txtbrinksarrivaltime" ErrorMessage="Enter Proper Value" CssClass = "normaltextsmallerbold" Display=Dynamic ID="Rangevalidator3" NAME="Rangevalidator1" MinimumValue=1 MaximumValue=9999999></asp:RangeValidator>
								<asp:CompareValidator Runat=server CssClass="normaltextsmallerbold" ControlToValidate = "txtarrivaltime" ControlToCompare="txtbrinksarrivaltime" Type=Integer Operator=GreaterThan ErrorMessage="Enter Proper Value" Display=Dynamic ID="Comparevalidator1" NAME="Comparevalidator1"></asp:CompareValidator>
								
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Restored 
										Time(Minutes) <font color="red"><b>*</b></font></span></td>
								<td vAlign="top" ><asp:textbox id="txtrestoredtime" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>&nbsp;
									<asp:textbox id="txtbrinksrestoredtime" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>
									<asp:requiredfieldvalidator id="Requiredfieldvalidator4" Runat="server" Display="Dynamic" CssClass = "normaltextsmallerbold" ErrorMessage="Please enter Arrival time"
										ControlToValidate="txtarrivaltime"></asp:requiredfieldvalidator>
										<asp:RangeValidator Runat=server ControlToValidate = "txtrestoredtime" ErrorMessage="Enter Proper Value" CssClass = "normaltextsmallerbold" Display=Dynamic ID="Rangevalidator4" NAME="Rangevalidator4" MinimumValue=1 MaximumValue=9999999></asp:RangeValidator>
										<asp:RangeValidator Runat=server ControlToValidate = "txtbrinksrestoredtime" ErrorMessage="Enter Proper Value" CssClass = "normaltextsmallerbold" Display=Dynamic ID="Rangevalidator5" NAME="Rangevalidator1" MinimumValue=1 MaximumValue=9999999></asp:RangeValidator>
										<asp:CompareValidator CssClass="normaltextsmallerbold" Runat=server ControlToValidate = "txtrestoredtime" ControlToCompare="txtbrinksrestoredtime" Type=Integer Operator=GreaterThan ErrorMessage="Enter Proper Value" Display=Dynamic ID="Comparevalidator2" NAME="Comparevalidator1"></asp:CompareValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" CssClass="fr2"  Rows=4 Width="312px"  TextMode=MultiLine MaxLength="500"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" ><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server"></asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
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
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server"></td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" accessKey="E" type="submit" value="Submit &amp; Exit" name="lbSave"
													runat="server"></td>
											<td vAlign="top" align="left" width="10%"><input id="btnclose" runat=server accessKey="c"  type="button" value="Cancel">
											<td width="42%"></td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2" ><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
							<tr>
								<td align="center" width="100%" colSpan="2"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
							</tr>
						</table>
</asp:Content>