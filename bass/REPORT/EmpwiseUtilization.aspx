<%@ Page Language="VB" AutoEventWireup="false" CodeFile="EmpwiseUtilization.aspx.vb" Inherits="EmpwiseUtilization"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Employee Wise Utilization
       Report</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
        function cancelme(pageurl) {
            window.location.href = pageurl;
        }

        function validate() {
            if (CountCB("ckroutno") == 0) {
                alert("Please select atleast one route no")
                return false;
            }
            else {
                return true;
            }

        }		
    </script>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
    </table>
    <table cellspacing="1" cellpadding="1" width="100%" border="0">
   
       <tr>
                        <td valign="top" width="20%" align="left" style="height: 110px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="Label7" runat="server" Text="Zone"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" style="height: 110px" bgcolor="#eeeeee">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div runat="server" id="d1" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkRegion" AutoPostBack="True"
                                                RepeatDirection="Horizontal" DataValueField="zoneid" DataTextField="zonename"
                                                RepeatColumns="3">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" AutoPostBack="true" CssClass="normalTextSmallerbold" ID="chlallregion" onClick="javascript:SelectAll(this.checked,this.id,'chkRegion');"
                                            Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
       <tr>
                        <td valign="top" width="20%" align="left" style="height: 110px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="Label1" runat="server" Text="Branch"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" style="height: 110px">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div runat="server" id="Div1" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" 
                                                ID="chkbranch" IsPostBack="True"
                                                RepeatDirection="Horizontal" DataValueField="branchid" DataTextField="branchname"
                                                RepeatColumns="3" AutoPostBack="True">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true" ID="chkallBranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                            Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
       <%--<tr>
                        <td valign="top" width="20%" align="left" style="height: 110px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="Label2" runat="server" Text="Employee Name"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" style="height: 110px" bgcolor="#eeeeee">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div runat="server" id="Div2" style="overflow: auto; position: absolute; height: 100px;
                                            border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                            width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkEmpName" 
                                                RepeatDirection="Horizontal" DataValueField="billtocustomerid" DataTextField="billtocustomer"
                                                RepeatColumns="3">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="chkAllEmployee" 
                                            onClick="javascript:SelectAll(this.checked,this.id,'chkEmpName');" Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>--%>
      
       <tr>
                        <td valign="top" align="left" style="width: 176px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblfrmdt" runat="server" Text="From Date"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" class="normalTextSmallerbold" colspan="2" bgcolor="#eeeeee">
                            <asp:TextBox runat="server" ID="txtfromdt" MaxLength="10" CssClass="fr4" 
                                ValidationGroup="test"></asp:TextBox>
                            [DD/MM/YYYY]&nbsp;&nbsp;&nbsp;<asp:RequiredFieldValidator 
                                ID="RequiredFieldValidator3" runat="server" 
                                ErrorMessage="Please enter From date" ControlToValidate="txtfromdt" 
                                ValidationGroup="test"></asp:RequiredFieldValidator>
                            &nbsp;&nbsp;&nbsp;
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" 
                                ErrorMessage="Please enter proper From Date Ex. 01/02/2007" ControlToValidate="txtfromdt"
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))" ValidationGroup="test"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
       <tr>
                        <td valign="top" align="left" style="width: 176px">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lbltodt" runat="server" Text="To Date"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                        </td>
                        <td valign="top" class="normalTextSmallerbold">
                            <asp:TextBox runat="server" ID="txttodt" MaxLength="10" CssClass="fr4"> </asp:TextBox>
                            [DD/MM/YYYY]&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         <asp:RequiredFieldValidator runat="server" ControlToValidate="txttodt" ErrorMessage="Please Insert To Date "
                                ID="Requiredfieldvalidator2"  ValidationGroup="test"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationGroup="test"
                                ErrorMessage="Please enter proper From Date Ex. 01/02/2007" ControlToValidate="txttodt" 
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
          <tr>
           <td valign="top" align="left" style="height: 15px; width: 20%">
                <span class="normalTextSmallerBold">Report Format <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee" width="80%" style="height: 15px">
                <asp:RadioButton ID="rdemprpt" runat="server" Enabled="True" GroupName="radio" Checked="True"  AutoPostBack="true" 
                    Text="Employeewise Detail" CssClass="normalTextSmallerBold"></asp:RadioButton>
                    <asp:RadioButton ID="rdbranchrpt" runat="server" GroupName="radio" Text="Branchwise Detail" AutoPostBack="true" CssClass="normalTextSmallerBold"/>
                    <asp:RadioButton ID="rdzonerpt" runat="server" GroupName="radio" Text="Zonewise Detail" AutoPostBack="true"  CssClass="normalTextSmallerBold"/>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2" >
                
                                <asp:Button runat="server" ValidationGroup="test" accesskey="s" CausesValidation="false" ID="lbsubmit" Text="Submit" OnClick="lbsubmit_Click" />
                               &nbsp
                                <input id="btnclose" accesskey="c" type="button"  onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose" /></td>
                 
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td>
                &nbsp;</td>
            <td class="normalTextSmaller" style="width: 567px">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td style="width: 567px" valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td align="center" width="100%" colspan="4">
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
