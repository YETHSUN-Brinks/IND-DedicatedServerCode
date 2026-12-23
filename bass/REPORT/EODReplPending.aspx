<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="EODReplPending.aspx.vb" Inherits="REPORT_EODReplPending" %>

<%--<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
</asp:Content>--%>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
     &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Route
        EOD/REPL Pending Report</font>
       
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content3">
<style type="text/css">
    .tableheight
    {
        height:200px;
        overflow:scroll;
    }
</style>
    <script language="javascript">

        function SelectAll(chkVal, idVal, conName) {

            var conlength = conName.length;
            var frm = document.forms[0];

            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5);
            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
                    if (chkVal == true) {
                        frm.elements[i].checked = true;
                    }
                    else {
                        frm.elements[i].checked = false;
                    }
                }
            }
        }


        function cancelme(pageurl) {

            window.location.href = pageurl;

        }

        function ValidationCheckadd() {
            var frm = document.forms[0];
            var vCount = 0;
            var vC = 0;
            for (i = 0; i < frm.length; i++) {
                if (frm.elements[i].name.indexOf('chklcitcustomer') != -1) {
                    if (frm.elements[i].checked == true) {
                        vCount++;
                    }
                }


            }
            if (vCount == 0) {

                alert('Please Select atleast One Customer')
                return false;

            }
            return true;
        }


        function CheckTodate() {

            var fromdate = document.getElementById('<%=txtfromdate.ClientID%>')
            var todate = document.getElementById('<%=txttodate.ClientID%>')

            if (fromdate.value != "") {
                if (getdateValidationGT('<%=txtfromdate.ClientID%>', 'From ') == false) {
                    return false;
                }

            }
            if (todate.value != "") {
                if (getdateValidationGT('<%=txttodate.ClientID%>', 'To ') == false) {
                    return false;
                }
            }
            if (Page_ClientValidate() == true) {
                return true;
            } else {
                return false;
            }
            return true;
        }



       

    </script>
    <table class="tan-border" cellspacing="2" cellpadding="2" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">EOD/REPL Pending Report </asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Region<font color="red"> <b></b></font></span>
            </td>
            <td valign="top" colspan="" bgcolor="#eeeeee">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%" >
                          <asp:Panel ID="panelchkzone" runat="server" Height="100px" 
                                ScrollBars="Vertical" BorderColor="Black" BorderStyle="Solid" 
                                BorderWidth="1px"> 
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkzone" RepeatDirection="Horizontal"
                                DataValueField="zoneid" DataTextField="zonename" AutoPostBack="true" RepeatColumns="4">
                            </asp:CheckBoxList>
                            </asp:Panel>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true"
                                ID="chlallzone" onClick="javascript:SelectAll(this.checked,this.id,'chkzone');"
                                Text="Select All" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b></b></font></span>
            </td>
            <%-- <td style="height: 19px" valign="top" >
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack =true  CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                            </td>--%>
            <td valign="top" colspan="">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                         <asp:Panel ID="panelchkbranch" runat="server" Height="200px" 
                                ScrollBars="Vertical" BorderColor="Black" BorderStyle="Solid" 
                                BorderWidth="1px"> 
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbranch"
                                RepeatDirection="Horizontal" DataValueField="branchid" DataTextField="branchname"
                                AutoPostBack="true" RepeatColumns="4">
                            </asp:CheckBoxList>
                            </asp:Panel>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true"
                                ID="chlallbranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                Text="Select All" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Billing Customer<font color="red"> <b></b></font>
                </span>
            </td>
            <%-- <td  valign="top" bgcolor="#eeeeee">
            <asp:DropDownList ID="ddlcustname"  runat="server" CssClass="fr2" DataTextField ="customername" DataValueField ="customerid">
           </asp:DropDownList>
                            </td>--%>
            <td valign="top" bgcolor="#eeeeee">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                         <asp:Panel ID="panelchkbillcust" runat="server" Height="200px" 
                                ScrollBars="Vertical" BorderColor="Black" BorderStyle="Solid" 
                                BorderWidth="1px"> 
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbillcust"
                                RepeatDirection="Horizontal" AutoPostBack="true" DataValueField="billtocustomerid"
                                DataTextField="billtocustomer" RepeatColumns="4">
                            </asp:CheckBoxList>
                            </asp:Panel>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="selall" AutoPostBack="true"
                                onClick="javascript:SelectAll(this.checked,this.id,'chkbillcust');" Text="Select All" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Service Customer<font color="red"> <b></b></font>
                </span>
            </td>           
            <td valign="top">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                         <asp:Panel ID="panelchkcust" runat="server" Height="100px" 
                                ScrollBars="Vertical" BorderColor="Black" BorderStyle="Solid" 
                                BorderWidth="1px"> 
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcust" RepeatDirection="Horizontal"
                                AutoPostBack="false" DataValueField="customerid" DataTextField="customername"
                                RepeatColumns="4">
                            </asp:CheckBoxList>
                            </asp:Panel>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkcust');"
                                Text="Select All" AutoPostBack="true" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Service Type<font color="red"> <b></b></font>
                </span>
            </td>           
            <td valign="top" bgcolor="#eeeeee">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                         <asp:Panel ID="panelchkServiceType" runat="server" Height="200px" 
                                ScrollBars="Vertical" BorderColor="Black" BorderStyle="Solid" 
                                BorderWidth="1px">  
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkServiceType" RepeatDirection="Horizontal"
                                AutoPostBack="false" DataValueField="servicetypeid" DataTextField="servicetype"
                                RepeatColumns="4">
                            </asp:CheckBoxList>
                            </asp:Panel>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="chkallServiceType" onClick="javascript:SelectAll(this.checked,this.id,'chkServiceType');"
                                Text="Select All" AutoPostBack="true" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

          <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">CBR Reason<font color="red"> <b></b></font>
                </span>
            </td>           
            <td valign="top">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                          <asp:Panel ID="panelchkcbrreason" runat="server" Height="200px" 
                                ScrollBars="Vertical" BorderColor="Black" BorderStyle="Solid" 
                                BorderWidth="1px">  
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcbrreason" RepeatDirection="Horizontal"
                                AutoPostBack="false" DataValueField="rejectedreasonid" DataTextField="rejectedreason"
                                RepeatColumns="4">
                            </asp:CheckBoxList>
                            </asp:Panel>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="chkallcbrreason" onClick="javascript:SelectAll(this.checked,this.id,'chkcbrreason');"
                                Text="Select All" AutoPostBack="true" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">ATM Officer 1<font color="red"> <b></b></font>
                </span>
            </td>           
            <td valign="top" bgcolor="#eeeeee">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%" >
                        <asp:Panel ID="panelchkatmofficer" runat="server" Height="200px" 
                                ScrollBars="Vertical" BorderColor="Black" BorderStyle="Solid" 
                                BorderWidth="1px">                                               
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkatmofficer" RepeatDirection="Horizontal"
                                AutoPostBack="false" DataValueField="employeeid" DataTextField="employeename" 
                                RepeatColumns="4">
                            </asp:CheckBoxList>
                            </asp:Panel>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="chkallcbrofficer" onClick="javascript:SelectAll(this.checked,this.id,'chkatmofficer');"
                                Text="Select All" AutoPostBack="true" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>



        <%--   <tr>
            <td  valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">ATM<font color="red"> <b></b></font></span></td>
            <td style="height: 19px; margin-left: 40px;" valign="top"  bgcolor="#eeeeee">
                <asp:CheckBox class="normalTextSmallerBold" ID="chkGroupByAtm" Checked ="false" runat="server" />               
                <asp:RadioButton GroupName="reportCriteria" class="normalTextSmallerBold" ID="optAllAtm" Text ="All" Checked ="true"   runat="server" /> <br />
                <asp:RadioButton GroupName="reportCriteria" class="normalTextSmallerBold" ID="optOnRouteAtm" Text ="On Route" runat="server"  /><br />
                <asp:RadioButton GroupName="reportCriteria" class="normalTextSmallerBold" ID="optNotOnRouteAtm" Text ="Not Route" runat="server" /><br />
            </td>
         </tr>--%>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">From Date<font color="red"> <b>*</b></font></span>
            </td>
            <td style="height: 19px" valign="top">
                <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:Label ID="lblformat" runat="server" CssClass="normaltextsmaller" Width="32px">dd/mm/yyyy</asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RegularExpressionValidator ID="Regularexpressionvalidator2" runat="server" CssClass="normaltextsmaller"
                    ControlToValidate="txtfromdate" ErrorMessage="Please enter proper error date Ex. 31/01/2006."
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                    Display="Dynamic"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="reqvdate" runat="server" CssClass="normaltextsmaller"
                    ControlToValidate="txtfromdate" ErrorMessage="Please enter date" Display="Dynamic"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">To Date<font color="red"> <b>*</b></font></span>
            </td>
            <td style="height: 19px" valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txttodate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:Label ID="Label1" runat="server" CssClass="normaltextsmaller" Width="32px">dd/mm/yyyy</asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" runat="server" CssClass="normaltextsmaller"
                    ControlToValidate="txtfromdate" ErrorMessage="Please enter proper error date Ex. 31/01/2006."
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                    Display="Dynamic"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normaltextsmaller"
                    ControlToValidate="txtfromdate" ErrorMessage="Please enter date" Display="Dynamic"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <%--<tr>
           <td valign="top" align="left" width="25%">
              <span class="normalTextSmallerbold">
                  <asp:Label ID="Label6" runat="server" Text="Report Style"></asp:Label></span></td>
                   <td valign="top">
                      <asp:RadioButtonList CssClass="normalTextSmallerbold" runat="server" ID="rblshow"
                         RepeatDirection="Horizontal">
                       <asp:ListItem Selected="True" Value="1" Text="Branch wise Summary"></asp:ListItem>
                       <asp:ListItem Value="2" Text="Branch wise Details"></asp:ListItem>
                       <asp:ListItem Value="3" Text="Customer Summary"></asp:ListItem>
                       <asp:ListItem Value="4" Text="Customer Details"></asp:ListItem>
                      </asp:RadioButtonList>
                   </td>
        </tr>--%>
        <%--<tr>
            <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
           <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">            
            <asp:ListItem >Excel</asp:ListItem>
                            </asp:DropDownList>     
        </tr>
        <tr>
         <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="Label1" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                    <asp:RadioButtonList CssClass="normalTextSmallerBold" runat="server" ID="rblReportList"
                        RepeatDirection="Vertical">
                        <asp:ListItem Selected="True" Value="1" Text="Customer MIS Report"></asp:ListItem>
                        <asp:ListItem  Value="2" Text="CMS Customer MIS Report"></asp:ListItem>
                        <asp:ListItem Value="3" Text="GBO Customer MIS Report"></asp:ListItem>
                    </asp:RadioButtonList>
            </td>
    
          
        </tr>--%>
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
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="24%">
                            &nbsp;
                        </td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px" onclick="return lbsubmit_onclick()">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                    id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                    name="btnclose" onclick="cancelme('../default.aspx');">
                        </td>
                        <td valign="top" align="left">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
    </table>
</asp:Content>
