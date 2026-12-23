<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="CDPDiscrepancyReport.aspx.vb" Inherits="REPORTS_CDPDiscrepancyReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">

    <script type="text/javascript" language="javascript">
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

        function load() {
            var load = window.open('AnnxReport.aspx', '', 'scrollbars=auto,menubar=no,height=650px,width=1320px,resizable=yes,toolbar=no,location=no,status=no');
            //            var answer = window.showModalDialog("CommonFile/UploadClaim.aspx", "", "dialogWidth:1350px; dialogHeight:560px; center:yes");
        }
    </script>
<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Master 
                Run&nbsp;</font>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0">       
            <tr>
                <td class="tableheaderText" align="left" bgcolor="#117fc0" colspan="2"   >
                    <asp:Label ID="lbltitle" runat="server">Discrepancy Report </asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="189">
                    <span class="normalTextSmallerBold">Branch<font color="red"> </font></span>
                </td>
                <td style="height: 19px" valign="top">
                    <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="true" CssClass="fr2"
                        DataTextField="branchname" DataValueField="branchid">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="189">
                    <span class="normalTextSmallerBold">Billing Customer<font color="red"> <b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList runat="server" ID="ddlbillcust" DataValueField="billtocustomerid"
                        DataTextField="billtocustomer" Enabled="True" AutoPostBack="True">
                    </asp:DropDownList>
                    <%--<asp:RangeValidator ID="Rangevalidator1" ControlToValidate="ddlbillcust" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Bill To Customer Name"
                    MaximumValue="99999" Type="Integer" MinimumValue="1"></asp:RangeValidator>--%>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="189">
                    <span class="normalTextSmallerBold">Customer Name<font color="red"> <b></b></font>
                    </span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlcustname" runat="server" CssClass="fr2" DataTextField="customername"
                        DataValueField="customerid">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="189">
                    <span class="normalTextSmallerBold">From Date<font color="red"> <b>*</b></font></span>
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
                    <span class="normalTextSmallerBold">To Date<font color="red"> <b>*</b></font></span>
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
                <td valign="top" align="left" width="189" style="height: 19px">
                    <span class="normalTextSmallerBold">Report Type<font color="red"> <b></b></font>
                    </span>
                </td>
                <td style="height: 19px" valign="top" class="normalTextSmallerBold" bgcolor="#eeeeee">
                    <asp:RadioButton GroupName="Annexure" ID="rdannx1" runat="server" Text="Client wise" Visible="false" />
                    <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdannx2" runat="server" Text="Daily report with status" Visible="false" />
                    <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdannx3" runat="server" Text="Monthly report" Visible="false" />
                    <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdannx4" runat="server" Text="Enhancement report " Visible="false" />
                    <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdannx5" runat="server" Text="System format (TO BE PROVIDED IN TEXT AS MENTIONED)" Visible="false" />
                    <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdannx6" runat="server" Text="Activation  / De-activation" Visible="false" />
                    <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdannx7"  runat="server" Text="Summary Billing Report" Visible="false" />
                    <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdannx8" runat="server" Text="Feasibility Check / Activation Through URL" Visible="false" />
                    <br />  
                    <asp:RadioButton GroupName="Annexure" ID="rdannx9" runat="server" Text="Discrepancy report" Checked="true" />
                       <br />
                   <asp:RadioButton GroupName="Annexure" ID="rdannx10" runat="server" Text="Nill Cash Pickup Transactions Report" Visible="false" />
                       <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdannx11" runat="server" Text="Pickup After 6:00PM report" Visible="false" />
                     <br />
                    <asp:RadioButton GroupName="Annexure" ID="rdannx12" runat="server" Text="Daily Pickup Report"  Visible="false"/>
					<br />
                <asp:RadioButton GroupName="Annexure" ID="rdannx13" runat="server" Text="Daily Modified Report"  Visible="false"/>
             
               <asp:Label ID="Lblrd" runat="server" Visible="false" Font-Size="Small" ForeColor="Red"
                        CssClass="normalTextSmaller" Text="Please select Report Type"></asp:Label>
                     <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please select report type" ControlToValidate="Annexure"></asp:RequiredFieldValidator>--%>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top">
                </td>
                &nbsp;</tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                        EnableClientScript="True"></asp:ValidationSummary>
                </td>
            </tr>
            <%--<tr>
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
        </tr>--%>
            <%--TEST --%>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td width="24%">
                                &nbsp;
                            </td>
                            <td valign="top" align="left">
                                <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                    style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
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
