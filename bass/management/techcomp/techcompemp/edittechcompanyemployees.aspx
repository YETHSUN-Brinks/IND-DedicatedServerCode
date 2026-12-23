<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.edittechcompanyemployees" MasterPageFile ="~/MPBASSMain.master"  CodeFile="edittechcompanyemployees.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Stop<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Tech Co.<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Tech Co.Emp Details</font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0" >
					
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Technical 
											Company <font color="red"><b>*</b></font></span></td>
									<td vAlign="top" >
										<asp:dropdownlist id="ddltechcomp" Runat="server" CssClass="fr2" DataTextField="techcompanyname" DataValueField="techcompanyid"></asp:dropdownlist>
										&nbsp;
										<A href="javascript:GetUrl('../../techcomp/techcomp/edittechcompany.aspx?flg=3&amp;su=')"><IMG alt="Add New City" src="../../../images/new.gif" border="0"></A>
										<asp:rangevalidator id="rngddltechcomp" MinimumValue="1" MaximumValue="9999999" Runat="server" CssClass="normalTextSmaller"
											Display="Dynamic" ErrorMessage="Please select Technical Company" ControlToValidate="ddltechcomp"></asp:rangevalidator></td>
								</tr>
								<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">
										 Employee Code <font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee" ><asp:textbox id="TxtTechcompempcode" Runat="server" CssClass="fr2" MaxLength="9"></asp:textbox>
								                  <asp:requiredfieldvalidator id="rfvTxtTechcompempcode" Runat="server" Display="Dynamic" ErrorMessage="Please enter Employee code"	ControlToValidate="TxtTechcompempcode" CssClass="normalTextSmaller"></asp:requiredfieldvalidator>								                
										</td>
							</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">
											 Employee Name <font color="red"><b>*</b></font></span>
									</td>
									<td vAlign="top" ><asp:textbox id="txttechcompempname" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:requiredfieldvalidator id="rfvtxttechcompempname" Runat="server" Display="Dynamic" ErrorMessage="Please enter Employee name"
											ControlToValidate="txttechcompempname" CssClass="normalTextSmaller"></asp:requiredfieldvalidator></td>
								</tr>
								
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Telephone</span></td>
								<td vAlign="top"  bgColor="#eeeeee">
									<asp:textbox id="txttelephone" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>
								</td>
							</tr>
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Cell 
										Number</span></td>
								<td vAlign="top" >
									<asp:textbox id="txtcellnumber" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Email 
										</span></td>
								<td vAlign="top" bgColor="#eeeeee" >
									<asp:textbox id="Txtemail" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>
								<asp:RegularExpressionValidator id="RegularExpressionValidator1" 
				runat="server" ErrorMessage="Plese Enter Valid Email ID" CssClass="normalTextSmaller" ControlToValidate="Txtemail" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator></td>
							</tr>
							
				<tr>
					<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Status <font color="red">
								<b>*</b></font></span></td>
					<td vAlign="top" >
						<asp:dropdownlist id="ddlstatus" Runat="server" CssClass="fr2" DataTextField="statusname" DataValueField="statusid"></asp:dropdownlist>
						&nbsp;<A href="javascript:GetUrl('../../general/status/editstatus.aspx?flg=3&amp;su=')"><IMG alt="Add New Status" src="../../../images/new.gif" border="0"></A>
						<asp:rangevalidator id="rngddlstatus" MinimumValue="1" MaximumValue="9999999" Runat="server" CssClass="normalTextSmaller"

							Display="Dynamic" ErrorMessage="Please select Status" ControlToValidate="ddlstatus"></asp:rangevalidator></td>
				<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" MaxLength="400" CssClass="fr2" TextMode=MultiLine Width="320px" Rows ="4"></asp:textbox></td>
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
											<td width="25%">&nbsp;</td>
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server" Accesskey="e"></td>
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
					<td vAlign="top" colSpan="2" ><span class="normalTextSmaller"><font color="red"><b>*</b></font>
							are required fields</span>&nbsp;
					</td>
				</tr>
				<tr>
						<td  vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
					</tr>
			</TABLE>
</asp:Content>