<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.CDPMISReport" CodeFile="CDPMISSumReport.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" MaintainScrollPositionOnPostback="true"  %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;CDP&nbsp;</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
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
        function SelectAll(chkVal, idVal, conName) {
            var conlength = conName.length;
            var frm = document.forms[0];

            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5)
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
    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="Label2" runat="server">Print out of CDP Customer Report </asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span></td>
            <td style="height: 19px" valign="top">
                <div style="height: 200; overflow: auto; border: solid 1px Black; border-color: Black">
                    <asp:CheckBoxList ID="chklBranch" runat="server" CssClass="normalTextSmaller" AutoPostBack="true" RepeatDirection="Horizontal"
                        RepeatColumns="5" DataValueField="branchid" DataTextField="branchname">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="10%">
                <asp:CheckBox ID="chkselectallbranch" onclick="javascript:return SelectAll(this.checked,this.id,'chklBranch');"
                    runat="server" CssClass="normalTextSmallerBold" Text="Select All"></asp:CheckBox></td>
        </tr>
        <tr style="visibility:hidden"  >
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span></td>
            <td style="height: 19px" valign="top">
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="true" Visible="false" CssClass="fr2"
                    DataTextField="branchname" DataValueField="branchid">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Billing Customer Name <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList runat="server" ID="ddlbillcust" DataValueField="billtocustomerid"
                    DataTextField="billtocustomer" AutoPostBack="True" OnSelectedIndexChanged="billtocustomerid_SelectedIndexChanged">
                </asp:DropDownList>
                <asp:RangeValidator ID="Rangevalidator1" ControlToValidate="ddlbillcust" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Bill To Customer Name"
                    MaximumValue="99999" Type="Integer" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" width="100%">
                 <table cellspacing="1" cellpadding="1" width="100%" border="0">
     <tr>
         <td valign="top" align="left" width="25%">
             <span class="normalTextSmallerBold">Customer Name<font color="red"> <b></b></font></span>
         </td>
         <td valign="top" width="65%">
              <div style="height: 150px; width: 100%; overflow-y: auto; border: 1px solid #ccc; padding: 5px;">
                 <asp:CheckBoxList ID="ckcustomer" runat="server" CssClass="normalTextSmaller" 
                      RepeatDirection="Horizontal" RepeatColumns="3" DataValueField="customerid" DataTextField="customername">
                 </asp:CheckBoxList>
             </div>
             <%--<asp:CheckBoxList ID="ckcustomer" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                 RepeatColumns="5" DataValueField="customerid" DataTextField="customername">
             </asp:CheckBoxList>--%>
         </td>
         <td valign="top" width="10%">
             <asp:CheckBox  ID="ckcustall" onclick="javascript:return SelectAll(this.checked,this.id,'ckcustomer');"
                 runat="server" CssClass="normalTextSmallerBold" Text="Select All" style="margin-left: 15px;"></asp:CheckBox></td>
     </tr>
 </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">From Date<font color="red"> <b></b></font></span>
            </td>
            <td style="height: 19px" valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter From date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">To Date<font color="red"> <b></b></font></span>
            </td>
            <td style="height: 19px" valign="top">
                <asp:TextBox ID="txttodate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter To date" ControlToValidate="txttodate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txttodate"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Email Status<font color="red"> <b></b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlemail" Visible="false" runat="server" CssClass="fr2">
                    <asp:ListItem Value="0" Selected="True">Email not Send</asp:ListItem>
                    <asp:ListItem Value="1">Email Send</asp:ListItem>
                    <asp:ListItem Value="2">All</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Report Type<font color="red"> <b></b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlrp" runat="server" CssClass="fr2">
                    <asp:ListItem Value="1" Selected="True">As per Deposit Slip</asp:ListItem>
                    <asp:ListItem Value="2">As per Physical Count</asp:ListItem>
                    <asp:ListItem Value="3">Difference</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>

        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="Label1" runat="server">Customer Report</asp:Label><font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlrtype" runat="server" CssClass="fr2">
                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                    <asp:ListItem Text="ICICI" Value="1"></asp:ListItem>
                    <asp:ListItem Text="HDFC" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Kotak" Value="3"></asp:ListItem>
                </asp:DropDownList>
                <asp:RangeValidator ID="Rangevalidator2" ControlToValidate="ddlrtype" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Report Name"
                    MaximumValue="99999" Type="Integer" MinimumValue="1"></asp:RangeValidator></td>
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
      <tr id="divburial" runat="server">
          <td width="24%">&nbsp;</td>
          <td valign="top" align="left">
              <label><input type="radio" id="rball" name="burialOption" value="ALL" runat="server"> ALL</label>&nbsp;&nbsp;
             <label><input type="radio" id="rbBurial" name="burialOption" value="Burial" runat="server"> Burial</label>&nbsp;&nbsp;
             <label><input type="radio" id="rbNonBurial" name="burialOption" value="Non-Burial" runat="server"> Non-Burial</label>
          </td>
          <td valign="top" align="left"></td>
      </tr>
     <tr>
         <td width="24%">&nbsp;</td>
         <td valign="top" align="left">
             <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                 style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;
             <asp:Button ID="btnsm" Visible="false" runat="server" Text="Send E-mail" />
             <input id="lbsendmail" visible="false" accesskey="S" type="submit" value="Send E-mail" name="lbsendmail"
                 runat="server" style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;
             <input id="btnclose" runat="server" style="width: 92px; height: 24px" accesskey="C" type="button"
                 value="Cancel" name="btnclose" onclick="cancelme('../default.aspx');"></td>
         <td valign="top" align="left"></td>
     </tr>
 </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td align="left">&nbsp;&nbsp;&nbsp;
                <asp:Panel runat="server" Visible="false" ID="pnlexcel">
                    <asp:DataGrid runat="server" ID="dgcdp">
                    </asp:DataGrid>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
        </tr>
    </table>
</asp:Content>
