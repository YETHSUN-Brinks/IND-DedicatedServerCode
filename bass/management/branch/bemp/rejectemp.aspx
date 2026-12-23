<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.rejectemp" MasterPageFile ="~/MPBASSMain.master" CodeFile="rejectemp.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="../../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Branch&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0">
											Reject Emp</font></font>
								 </asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
		
			
						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Employee Name
										<font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top">
									<asp:Label   CssClass ="normalTextSmaller" ID="lblempname"  Runat=server ></asp:Label>
								</td>
							</tr>
							<tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Main Reason<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList AutoPostBack="True" ID="ddlreasons" DataTextField="rejectedreason"
                    DataValueField="rejectedreasonid" runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp; 
                <asp:RangeValidator runat="server" ID="rgvreasons" ControlToValidate="ddlreasons"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Reason"
                    Type="Integer" MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Sub Reason<font color="red"> <b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddlreason" DataTextField="rejectedreason" DataValueField="rejectedreasonid"
                    runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp;
                <asp:RangeValidator runat="server" ID="rgvres" ControlToValidate="ddlreason" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Transfer Reason" Type="Integer"
                    MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" bgcolor="#eeeeee" >
									<asp:textbox id="txtremarks" Runat="server" CssClass="fr2" MaxLength="500" Rows='4' Width='320'
										TextMode="MultiLine"></asp:textbox>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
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
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Reject" name="lbsubmit" runat="server" accesskey="s">
											</td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Reject &amp; Exit" name="lbSave" runat="server"
													accesskey="e">
											<td vAlign="top" align="left" width="52%">
												<input id="btnclose" type="button" value="Cancel" accesskey="c" runat="server">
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
								<td vAlign="top" colSpan="2" height="215"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
						</table>
					
			</asp:Content>
		