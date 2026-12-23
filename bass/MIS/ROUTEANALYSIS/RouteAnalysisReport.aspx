<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.RouteAnalysisReport" CodeFile="RouteAnalysisReport.aspx.vb"   MasterPageFile="~/MPBASSMain.master"%>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
     &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">MIS</font>
            <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">Route Analysis</font>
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
    	   	  
    </script>
    

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">BAIPL Detailed Route Analysis </asp:Label></td>
        </tr>
       
         <tr>
            <td  valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b></b></font></span></td>
            <td style="height: 19px" valign="top" >
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack =true  CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                            <asp:RangeValidator ID="rv" runat=server CssClass="normalTextSmaller" ErrorMessage="Please select branch." MinimumValue=1 MaximumValue=99999 ControlToValidate="ddlbranch" Display=Dynamic></asp:RangeValidator>
                            </td>

        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Route No<font color="red"> <b></b></font></span></td>
            <td  valign="top" bgcolor="#eeeeee" style="height: 60px">
            <table width="100%" border="0" cellspacing="0" cellpadding="0">
             <tr>
                <td width="85%">
                <div id="divservicesubgroup" runat=server style="overflow: auto; position:relative ; height: 60px;
                   border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                   width: 555px; border-bottom: black 1px solid; background-color: transparent;" >
            <asp:CheckBoxList id="chklrouteno" runat="server" CssClass ="normalTextSmaller" AutoPostBack=false DataValueField="routeid" DataTextField="routeno" RepeatLayout=Table RepeatColumns=10></asp:CheckBoxList>
            </div>
                            </td>
                            <td align="right" valign="middle" width="15%"  >
                    <asp:CheckBox ID="chkall" runat=server Text="All" AutoPostBack=false CssClass="normalTextSmallerBold" onClick="javascript:SelectAll(this.checked,this.id,'chklrouteno');" />
                 </td>
                            </tr>
                            </table>
                            </td>

               
        </tr>
        
         <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">From Date<font color="red"><b>*</b></font></span></td>
            <td  valign="top">
                <asp:TextBox ID="txtfromdate" runat="server" ></asp:TextBox><span
                        class="normalTextSmallerBold">(dd/mm/yyyy) </span>
                        <asp:RequiredFieldValidator ID="rfv" runat=server ErrorMessage="Please enter from date." CssClass="normalTextSmaller" ControlToValidate="txtfromdate" Display=Static></asp:RequiredFieldValidator>
                 <asp:RegularExpressionValidator ID="rgtxtfromdate" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper Run Date Ex. 01/02/2006"
                       ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
              
        </tr>
                    
      
        <tr>
            <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee" >
           <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
            <asp:ListItem >PDF</asp:ListItem>
            <asp:ListItem >HTML</asp:ListItem>
            <asp:ListItem >Excel</asp:ListItem>
                            </asp:DropDownList>     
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
                                    name="btnclose" onclick="cancelme('../../default.aspx');"></td>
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
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
