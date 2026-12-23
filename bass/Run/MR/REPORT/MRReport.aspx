<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.MRReport" CodeFile="MRReport.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp;Master Run&nbsp;</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
    function SelectAll(chkVal, idVal,conName) 
			    {
				    var conlength = conName.length;
				    var frm = document.forms[0];
    				
				    if (idVal.indexOf('conName') != -1 && chkVal == true)					
					      alert(5)
						    for (i=0; i<frm.length; i++) {
								    if (idVal.indexOf (idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
										    if(chkVal == true) {										       
											    frm.elements[i].checked = true; 
										     } 
										    else  {
											    frm.elements[i].checked = false; 
										    }
									     } 
							    } 
	   	   	    }
	   	   	    
	   	   	    
	  
	   
	   ///////////////////////////////////////////////////////////////////////////////////////
	   	   	
function getCheck(chkVal, idVal,conName)
	{	var count = 0;
        var conlength = conName.length;
		var frm = document.forms[0];
				
						for (i=0; i<frm.length; i++) {
								if (idVal.indexOf (idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {

								    if (frm.elements[i].checked == true) {																		    
											count = count + 1; 									
										 } 
										
									 } 
							} 	
	
	if (count > 0)
	    {
//		if (confirm("Do you want to Checkin the Selected Employees ?")==true)
//			return true;
//		else 
//	     	return false;
	    }
	     else
	     {
	        alert("Please Select atleast one Run No");
	        return false;
	     }
	 }
///////////////////////////////////////////////////////////////////////////////////////
	   
    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" width="15%" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server">Print Out Master Run </asp:Label></td>
            <%--<td style="height: 19px" valign="top" width="60%" bgcolor="#117fc0" >                
            </td>--%>
            <%--<td style="height: 19px" valign="top" width="25%" bgcolor="#117fc0">
            </td>--%>
            <%--   <td class="tableHeaderText"  align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Print Out Master Run </asp:Label>
             </td>--%>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span>
            </td>
            <td style="height: 19px" valign="top" width="60%">
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="true" CssClass="fr2"
                    DataTextField="branchname" DataValueField="branchid">
                </asp:DropDownList>
                 <%--<asp:RequiredFieldValidator ID="Requiredfieldvalidator" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter branch" ControlToValidate="ddlbranch"></asp:RequiredFieldValidator>--%>
                     <asp:RangeValidator ID="Rangevalidator7" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select branch" ControlToValidate="ddlbranch"
                    Type="integer" MaximumValue="999999999" MinimumValue="1"></asp:RangeValidator>
            </td>
            <td style="height: 19px" valign="top" width="25%">
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <span class="normalTextSmallerBold">Route No<font color="red"> <b></b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee" width="60%">
                <%--<asp:DropDownList ID="ddlrunno"  runat="server" CssClass="fr2" 
            DataTextField ="runno" DataValueField ="masterrunid"></asp:DropDownList>--%>
                <asp:CheckBoxList ID="ddlrunno" runat="server" CssClass="normalTextSmaller" RepeatColumns="8"
                    DataTextField="RouteNo" DataValueField="RouteNo">
                </asp:CheckBoxList>
                <%--<asp:CheckBox ID="CheckBox1" onclick="javascript:return SelectAll(this.checked,this.id,'ddlrunno');" runat="server" CssClass="normalTextSmallerBold"
          Text="Select All"></asp:CheckBox>--%>
            </td>
            <td valign="top" width="25%" align="right" bgcolor="#eeeeee" colspan="3">
                <asp:CheckBox ID="chkbranchall" Visible="true" onclick="javascript:return SelectAll(this.checked,this.id,'ddlrunno');"
                    runat="server" CssClass="normalTextSmallerBold" Text="Select All"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <span class="normalTextSmallerBold">Day's<font color="red"> <b></b></font></span>
            </td>
            <td valign="top" width="60%">
                <%--<asp:DropDownList ID="ddlrunno"  runat="server" CssClass="fr2" 
            DataTextField ="runno" DataValueField ="masterrunid"></asp:DropDownList>--%>
                <asp:CheckBoxList ID="Chkdays" runat="server" CssClass="normalTextSmaller" RepeatColumns="4" RepeatDirection="Horizontal"  >
                    <asp:ListItem Text ="Monday" Value =1></asp:ListItem>
                    <asp:ListItem Text ="Tuesday" Value =2></asp:ListItem>
                    <asp:ListItem Text ="Wednesday" Value =3></asp:ListItem>
                    <asp:ListItem Text ="Thursday" Value =4></asp:ListItem>
                    <asp:ListItem Text ="Friday" Value =5></asp:ListItem>
                    <asp:ListItem Text ="Saturday" Value =6></asp:ListItem>
                    <asp:ListItem Text ="Sunday" Value =7></asp:ListItem>
                </asp:CheckBoxList>
                <%--<asp:CheckBox ID="CheckBox1" onclick="javascript:return SelectAll(this.checked,this.id,'ddlrunno');" runat="server" CssClass="normalTextSmallerBold"
          Text="Select All"></asp:CheckBox>--%>
            </td>
            <td valign="top" width="25%" align="right" colspan="3">
                <asp:CheckBox ID="Chkdaysall" Visible="true" onclick="javascript:return SelectAll(this.checked,this.id,'Chkdays');"
                    runat="server" CssClass="normalTextSmallerBold" Text="Select All"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee" width="75%">
                <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
                    <asp:ListItem>PDF</asp:ListItem>
                    <asp:ListItem>HTML</asp:ListItem>
                    <asp:ListItem>Excel</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td style="height: 19px" bgcolor="#eeeeee" valign="top" width="25%">
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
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
                                    name="btnclose" onclick="cancelme('../../../default.aspx');"></td>
                        <td valign="top" align="left">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
