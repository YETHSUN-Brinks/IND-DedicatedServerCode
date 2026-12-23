<%@ Page Language="VB" AutoEventWireup="false" CodeFile="editbranchemp.aspx.vb" Inherits="BASS.management_UserStatus_editbranchemp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Edit RSP/NickName Allocation</title>
     <LINK id="LINK1" href="../../../Css/Styles.css" type="text/css"  runat=server rel="stylesheet">
         <!-- #Include virtual="../../../js/global.js" -->
</head>
<body topmargin="0" leftmargin="0"  id="mybody"  runat=server>
    <!-- #Include  virtual="/admin/includes/menu.inc" -->
    
    <form id="form1" runat="server">
     
        <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
            <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <!--#Include Virtual="../../../includes/top.inc"-->
                </td>
            </tr>
            <tr>
                <td colspan="2" height="1" bgcolor="#0066cc">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif"  border="0"  height="1"></td>
            </tr>
            <tr>
                <td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
							<TD colSpan="2" valign="top"  width="30%">
							<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Employee Master<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit RSP/NickName Allocation</font>
							</TD>
								
								
							</tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" bgcolor="#0066cc" height="1">
                    <img id="Img1" src="../../../images/0x0.gif" runat="server" border="0" height="1"></td>
            </tr>
            <tr>
                <td valign="top" width="20%" bgcolor="#eeeeee"><!--#Include Virtual="../../../includes/left.inc"--></td>
					<TD width="80%" bgcolor="#ffffff" valign="top">
						<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
								<td valign="top">
                            
<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch<font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" ><asp:dropdownlist id="ddlbranch" Runat="server" CssClass="fr2" DataValueField="branchid"  AutoPostBack=true DataTextField="branchname"></asp:dropdownlist>&nbsp;<A href="javascript:GetUrl('../branch/editbranch.aspx?flg=3&amp;su=')"><IMG alt="Add New Branch" src="../../../images/new.gif" border="0"></A>
									<asp:rangevalidator id="Rngddlbranch" Runat="server" ControlToValidate="ddlbranch" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select branch " Type="integer" Display="Dynamic" CssClass="normalTextSmaller"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Employee<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:dropdownlist id="ddlemp" Runat="server" CssClass="fr2" DataTextField="fname" DataValueField="employeeid" AutoPostBack="true"></asp:dropdownlist>&nbsp;<a href="javascript:GetUrl('../bemp/editbranchemployees.aspx?flg=3&amp;su=')"><img src="../../../images/new.gif" border="0" alt="Add New Status"></a>
									<asp:RangeValidator ID="rvemp" ControlToValidate="ddlemp" CssClass="normaltextsmaller" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please select the employee" MaximumValue="9999999" MinimumValue="1" Runat="server" Type="Integer"></asp:RangeValidator>           
									</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Nick Name <font color="red">
											<b></b></font></span>
								</td>
								<td vAlign="top" ><asp:textbox id="txtnick" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox></td>
							<tr>
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">MH Lock 
										Access <font color="red"><b></b></font></span>
								</td>
								<td   align=left vAlign="top"  width="75%"  bgColor="#eeeeee">
									<asp:CheckBox ID="cbmhlock" CssClass="fr2"  AutoPostBack="True"  Checked="False" Runat="server"></asp:CheckBox>
										&nbsp;<asp:textbox id="txtrsp1" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox><asp:requiredfieldvalidator id="rqvrsp1" Runat="server" ControlToValidate="txtrsp1"  ErrorMessage="	Please Enter MH LOCK RSP1 For Employee"
											Display="Dynamic" CssClass="normalTextSmaller"></asp:requiredfieldvalidator>
										&nbsp;
										<asp:label Visible= False ID="lbltkmh"  CssClass=normalTextSmallerBold Runat ="server">MH Touch key ID</asp:label> 
										&nbsp;&nbsp;<asp:textbox id="txttkidmh" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox>
								</td>															
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">SNG Lock 
										Access <font color="red"><b></b></font></span>
								</td>
								<td vAlign="top" >
									<asp:CheckBox ID="cbsnglock" CssClass="fr2"  AutoPostBack =True Checked="False" Runat="server"></asp:CheckBox>
										&nbsp;<asp:textbox id="txtsnglock" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox>
										<asp:RequiredFieldValidator ID="rfvsng" Runat="server" CssClass="normaltextsmaller"  ControlToValidate="txtsnglock" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please Enter SNG LOCK Number"></asp:RequiredFieldValidator>
										&nbsp;<asp:label Visible= False ID="lbltouchkey"  CssClass=normalTextSmallerBold Runat ="server">SNG Touch key ID</asp:label> 
										&nbsp;<asp:textbox id="txttouchkey" Runat="server"  Visible =False MaxLength="50" CssClass="fr2"></asp:textbox>										
								</td>
							<tr>
								<td vAlign="top" align="left" width="25%"><span  class="normalTextSmallerBold">Manual/fixed 
										Access <font color="red"><b></b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:CheckBox ID="cbfixedCheckbox2"  AutoPostBack=True CssClass="fr2" Checked="False" Runat="server"></asp:CheckBox>&nbsp;
									<asp:textbox id="txtmanuallock" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox><asp:RequiredFieldValidator id="rfvmanual" ControlToValidate="txtmanuallock" CssClass="normaltextsmaller" Display ="Dynamic" EnableClientScript="True" ErrorMessage="Please enetr the manual lock number" Runat="server"></asp:RequiredFieldValidator>     
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold"> IsBackup
										 <font color="red"><b></b></font></span>
								</td>
								<td vAlign="top">
									<asp:CheckBox ID="cbisbackup"  AutoPostBack=false CssClass="fr2" Checked="False" Runat="server"></asp:CheckBox>&nbsp;
								</td>
							</tr>
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Question <font color="red">
											<b></b></font></span>
								</td>
								<td vAlign="top" ><asp:textbox id="txtquestion" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox></td>
							<tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Answer<font color="red">
											<b></b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee" ><asp:textbox id="txtanswer" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox></td>
							<tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" ><asp:textbox id="txtremarks" Runat="server" MaxLength="250" CssClass="fr2" TextMode="MultiLine"
									Rows='4' Width='320'></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" ><asp:textbox id="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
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
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server" Accesskey="e"></td>
											<td vAlign="top" align="left" width="10%"><input id="btnclose" type="button" value="Cancel" accesskey="c" name="btnclose" runat="server">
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
									<td  vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/footer.inc"--></td>
							</tr>
						</table>
			
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
            </tr>
            <tr>
                <td width="20%">
                    &nbsp;</td>
                <td align="center">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td>
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Label ID="lblcr" Font-Names="arial" Font-Size="Smaller" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
