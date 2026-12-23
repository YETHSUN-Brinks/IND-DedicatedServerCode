<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.CDPCallReport" CodeFile="CDPCallReport.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;CDP
                Report&nbsp;</font>
</asp:Content>

<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
   <script language =javascript >
function CheckOff(ddl1,ddl2,cbcount){
       var ddlsel1 = ddl1.options[ddl1.selectedIndex].value;
       var ddlsel2 = ddl2.options[ddl2.selectedIndex].value;
       
           
        if(ddlsel1==0)
	{
		ddl1.focus();
		alert("Please Select Month");
		return false;
	}
	 if(ddlsel2==0)
	{
		ddl2.focus();
		alert("Please Select Year");
		return false;
	}
	if(checkcblist()==false){
	return false;
	}
	
	}
	function checkcblist()
{
       //var manish
       
		var frm = document.forms[0];
				var vCount = 0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('cbcount') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					}
					
				if (vCount==0)
				{	
					alert('Please Select atleast Counted')
					return false;
				}
					else
				{
					return true;
				}
				}
	
	
	
	
</script> 
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tbody>
            <tr>
                <td class="tableheaderText" align="left" bgcolor="#117fc0" colspan="3">
                    <asp:Label ID="lbltitle" runat="server" Text="CDP Call Reports"></asp:Label></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblbankid" runat="server" Text="Zone"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top" colspan="">
                    <table border="0" width="100%" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="85%">
                                <asp:CheckBoxList runat="server" AutoPostBack="true" CssClass="normalTextSmallerbold"
                                    ID="chkzone" RepeatDirection="Horizontal" DataValueField="zoneid" DataTextField="zonename"
                                    RepeatColumns="4">
                                </asp:CheckBoxList></td>
                            <td align="right" valign="top">
                                <asp:CheckBox runat="server" AutoPostBack="true" CssClass="normalTextSmallerbold"
                                    ID="chkallzone" onClick="javascript:SelectAll(this.checked,this.id,'chkzone');"
                                    Text="Select All" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label7" runat="server" Text="Branch"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top" colspan="" bgcolor="#eeeeee">
                    <table border="0" width="100%" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="85%">
                                <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbranch"
                                    RepeatDirection="Horizontal" AutoPostBack="true" DataValueField="branchid" DataTextField="branchname"
                                    RepeatColumns="4">
                                </asp:CheckBoxList></td>
                            <td align="right" valign="top">
                                <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true" ID="chlallbranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                    Text="Select All" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label4" runat="server" Text="Customer"></asp:Label></span></td>
                <td valign="top">
                 <table border="0" width="100%" cellspacing="0" cellpadding="0">
                 <tr>
                 <td width="85%">
                    <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcust" RepeatDirection="Horizontal"
                        DataValueField="customerid" DataTextField="customername" RepeatColumns="4">
                    </asp:CheckBoxList></td>
                <td align="right" valign="top">
                    <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkcust');"
                        Text="Select All" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                </tr> 
                </table> 
                </td> 
            </tr>
            <tr>
                <td valign="top" align="left" width="189">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label1" runat="server" Text="Counted"></asp:Label></span></td>
                <td style="height: 19px" valign="top">
                <asp:CheckBoxList id="cbcount"    RepeatColumns =2 CssClass ="normalTextSmallerBold" runat=server >
                <asp:ListItem value=1 Selected =True >Yes</asp:ListItem>
                <asp:ListItem value=0 >No</asp:ListItem>
                </asp:CheckBoxList>
                 
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Month </span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlmonth" runat="server" CssClass="fr2" DataTextField="monthname"
                        DataValueField="monthid">
                    </asp:DropDownList>&nbsp;&nbsp;
                    <asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlmonth"	ErrorMessage="Please enter Month" Display="Dynamic"></asp:requiredfieldvalidator>
                    <span class="normalTextSmallerBold">Year </span>&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlyear" runat="server" CssClass="fr2" DataTextField="year"
                        DataValueField="yearid">
                    </asp:DropDownList>
                    <asp:requiredfieldvalidator id="Requiredfieldvalidator2" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlyear"	ErrorMessage="Please enter Year" Display="Dynamic"></asp:requiredfieldvalidator>
                    
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedby" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top">
                    <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
                        <asp:ListItem>PDF</asp:ListItem>
                        <asp:ListItem>HTML</asp:ListItem>
                        <asp:ListItem>Excel</asp:ListItem>
                    </asp:DropDownList>
            </tr>
            <tr>
                <td colspan="2">
                   <asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"></asp:validationsummary>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td width="24%">
                                &nbsp;</td>
                            <td valign="top" align="left">
                                <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                    style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                        id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                        name="btnclose" onclick="cancelme('../default.aspx');"></td>
                            <td valign="top" align="left">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span></td>
            </tr>
            <tr>
                <td valign="top" colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit : <b>ALT+S ;</b></span>&nbsp;
                    &nbsp; <span class="normalTextsmaller">Cancel : <b>ALT+C</b></span></td>
            </tr>
        </tbody>
    </table>
</asp:Content>
