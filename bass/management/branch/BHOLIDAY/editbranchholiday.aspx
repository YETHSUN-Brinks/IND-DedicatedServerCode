<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editbranchholiday"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editbranchholiday.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Holiday<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Holiday Allocation</font> 
								
 </asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

			<script language=javascript>
		<!--
		function ValidationCheck(){
				var frm = document.forms[0];
				var vCount = 0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('cblcustomer') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					
					}
					
				if (vCount==0)
				{
					
					alert('Please Select atleast One Holiday')
					return false;
					
				}
					else
				{
					return true;
				}
				}
	//-->
		</script>

	<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<TBODY>
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch <font color="red">
												<b>*</b></font></span></td>
									<td vAlign="top"><asp:dropdownlist id="ddlbranch" Runat="server" AutoPostBack="True" DataValueField="branchid" DataTextField="branchname"
											CssClass="fr2"></asp:dropdownlist>&nbsp;<A href="javascript:GetUrl('../branch/editbranch.aspx?flg=3&amp;su=')"><IMG alt="Add New Branch" src="../../../images/new.gif" border="0"></A>
										<asp:rangevalidator id="Rngddlbranch" Runat="server" CssClass="normalTextSmaller" Type="integer" MaximumValue="999999"
											MinimumValue="1" ControlToValidate="ddlbranch" ErrorMessage="Please select branch " Display="Dynamic"></asp:rangevalidator></td>
								</tr>
								
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch <font color="red">
												<b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee"> 
									        <asp:dropdownlist ID="ddlyear" AutoPostBack="true" Runat="server" Width="75"  CssClass="fr2"></asp:dropdownlist>
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Holiday</span></td>
									<td vAlign="top"  width="75%">
										<table width="100%">
											<tr>
												<td vAlign="top" width="85%">
													<asp:checkboxlist id="cblcustomer" Runat="server" DataValueField="holidayid" RepeatColumns="2" DataTextField="holiday"
														CssClass="normalTextSmallerbold"></asp:checkboxlist>
												</td>
												<td vAlign="top"  width="15%">
													<asp:CheckBox ID="cbholiday" OnClick="javascript: return SelectAll (this.checked, this.id,'cblcustomer');"
														Runat="server" Text="Select All" CssClass="normalTextSmallerbold"></asp:CheckBox>
												</td>
											</tr>
										</table>
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" CssClass="fr2" Rows="4" TextMode="MultiLine" Width="320px"
											MaxLength="500"></asp:textbox></td>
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
												<td vAlign="top" align="left" width="10%"><input accessKey="c" id="btnclose" runat="server" type="button" value="Cancel"></td>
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
									<td vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
								</tr>
				</tr>
				<tr>
					<td align="center" width="100%" colSpan="2"><!--#include File="../../../includes/footer.inc"--></td>
				</tr>
			</TABLE>
		</asp:Content>
