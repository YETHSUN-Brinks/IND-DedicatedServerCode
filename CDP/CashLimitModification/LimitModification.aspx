<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true"
    CodeFile="LimitModification.aspx.cs" Inherits="CashLimitModification_LimitModification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Cash Limit
    Modification&nbsp;
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
     &nbsp;<script type="text/javascript">

        $(function () {
            $("[id$=txteffectivedate]").datepicker({
                dateFormat: 'dd-mm-yy'

            });

        });

        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        function IsNumeric(e) {
            var keyCode = e.which ? e.which : e.keyCode
            var ret = ((keyCode >= 48 && keyCode <= 57) || specialKeys.indexOf(keyCode) != -1);
            document.getElementById("error").style.display = ret ? "none" : "inline";
            return ret;

            //ctl00_CPH2_txtnewlimit
        }

        function ValidateDate() {
            //debugger
            var chkdate = document.getElementById("ctl00_CPH2_txteffectivedate").value
            //            if (document.getElementById("date_slot").value == "") {
            //                alert("Please enter the Date..!!")
            //                hh.date_slot.focus();
            //                return false;
            //            }
            //            else 
            if (!chkdate.match(/^(\d{1,2})-(\d{1,2})-(\d{4})$/)) {
                //alert('date format is wrong');
                document.getElementById("ctl00_CPH2_divdateformat").style.display = "block";
                document.getElementById("ctl00_CPH2_txteffectivedate").value = "";
                document.getElementById("ctl00_CPH2_txteffectivedate").focus();
                return false;
            }
            else {
                document.getElementById("ctl00_CPH2_divdateformat").style.display = "none";
                document.getElementById("ctl00_CPH2_divemptydata").style.display = "none";
                return true;
            }
            //ctl00_CPH2_ddlStop
            //ctl00_CPH2_txtnewlimit
        }

        function ValidateBlankData() {
            //debugger
            //var chkstopddl = document.getElementById("ctl00_CPH2_ddlStop");
            //var ddlvalue = chkstopddl.selectedIndex = 0;
            var chktxtlimit = document.getElementById("ctl00_CPH2_txtnewlimit").value;
            var chktxtdate = document.getElementById("ctl00_CPH2_txteffectivedate").value;
            // if (ddlvalue == 0 && chktxtlimit == "" && chktxtdate == "")
            if ((chktxtlimit == "" && chktxtdate == "") || (chktxtlimit != "" && chktxtdate == "") || (chktxtlimit == "" && chktxtdate != "")) {
                //alert('date format is wrong');               
                document.getElementById("ctl00_CPH2_divemptydata").style.display = "block";
                return false;
            }
            else {
                document.getElementById("ctl00_CPH2_divemptydata").style.display = "none";
                return true;
            }

        }


        function ShowProgress() {
        //debugger
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        }
      
    </script><style type="text/css">
    .modal
    {
        position: fixed;
        top: 0;
        left: 0;
        background-color: Gray;
        z-index: 99;
        opacity: 0.8;
        filter: alpha(opacity=80);
        -moz-opacity: 0.8;
        min-height: 100%;
        width: 100%;
    }
    .loading
    {
        font-family: Arial;
        font-size: 10pt;
        border: 5px solid #67CFF5;
        width: 200px;
        height: 100px;
        display: none;
        position: fixed;
        background-color: White;
        z-index: 999;
    }
</style><fieldset>
        <div>
            <table width="100%" cellpadding="10">
                <tr>
                    <td class="smlheading" width="20%">
                        <asp:RadioButton ID="RdoStopwise" GroupName="RdoCash" AutoPostBack="true" Text="Stopwise Cash Limit"
                            runat="server" Checked="true" OnCheckedChanged="RdoStopwise_CheckedChanged" />
                        <%--<input type="radio" id="chkstopcash" name="RdoCashbulk" checked="checked" />Stopwise Cash Limit
                        <input type="radio" id="chkbulkcash" name="RdoCashbulk" />Bulk Cash Limit--%>
                    </td>
                    <td class="smlheading">
                        <asp:RadioButton ID="RdoBulk" GroupName="RdoCash" Text="Bulk Cash Limit" runat="server"
                            AutoPostBack="true" OnCheckedChanged="RdoBulk_CheckedChanged" />
                    </td>
                </tr>
            </table>
        </div>
        <div id="divstopwise" runat="server">
            <table width="100%" cellpadding="0" cellspacing="10">
                <tr>
                    <td class="smlheading" style="width: 9%">
                        Branch:
                    </td>
                    <td style="width:15%">

                        <asp:DropDownList ID="ddlBranchName" Width="160px" runat="server" AutoPostBack="True"
                            OnSelectedIndexChanged="ddlBranchName_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>

                    <td nowrap class="smlheading" style="width:9%">
                        Billing Customer :
                    </td>
                    <td style="width:15%">
                        <asp:DropDownList ID="ddlBilltocustomer" Width="160px" runat="server" AutoPostBack="True" style="margin-left:0px"
                            OnSelectedIndexChanged="ddlBilltocustomer_SelectedIndexChanged" AppendDataBoundItems="true"
                            OnDataBound="ddlBilltocustomer_DataBound">
                            <%--<asp:ListItem Value="0">-- Select--</asp:ListItem>--%>
                        </asp:DropDownList>
                    </td>

                     <td class="smlheading" style="width:9%">
                        Customer :
                    </td>
                    <td style="width:12%">
                        <asp:DropDownList ID="ddlCustomerName" Width="160px" runat="server" AutoPostBack="True" style="margin-left:0px"
                            OnSelectedIndexChanged="ddlCustomerName_SelectedIndexChanged" OnDataBound="ddlCustomerName_DataBound">
                            <%--<asp:ListItem Value="0">-- Select--</asp:ListItem>--%>
                        </asp:DropDownList>
                    </td>
                  
                </tr>
             
                <tr>
                    <td class="smlheading">
                        Route:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlRoute" Width="160px" runat="server" AutoPostBack="True" 
                            OnSelectedIndexChanged="ddlRoute_SelectedIndexChanged" OnDataBound="ddlRoute_DataBound">
                            <%--<asp:ListItem Value="0">-- Select--</asp:ListItem>--%>
                        </asp:DropDownList>
                    </td>
                     <td class="smlheading">
                        Stop:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlStop" Width="160px" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlStop_SelectedIndexChanged" style="margin-left:0px"
                            OnDataBound="ddlStop_DataBound">
                            <%--<asp:ListItem Value="0">-- Select--</asp:ListItem>--%>
                        </asp:DropDownList>
                    </td>
                     <td nowrap class="smlheading">
                        Current Cash Limit:
                    </td>
                    <td>
                        <asp:TextBox ID="txtcurrentlimit" runat="server" Width="159px" Enabled="false" style="margin-left:0px"></asp:TextBox>
                    </td>
                    
                </tr>
               
                <tr>
                   
                    <td nowrap class="smlheading">
                        <span><font color="red"><b>*</b></font>New Cash Limit:</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtnewlimit" runat="server" onkeypress="return IsNumeric(event);"
                            ondrop="return false;" onpaste="return false;" MaxLength="10" 
                            Width="160px"></asp:TextBox>
                    </td>
                    <td class="smlheading">
                        <span><font color="red"><b>*</b></font>Effective Date:</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txteffectivedate" runat="server" Onchange="ValidateDate();" 
                            Width="161px" style="margin-left:0px" placeholder ="dd-mm-yyyy"></asp:TextBox>
                    </td>
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter Date" ControlToValidate="txteffectivedate"></asp:RequiredFieldValidator>--%>
                    <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ControlToValidate="txteffectivedate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
               
                </tr>
            </table>
            <div id="divdateformat" style="display: none" runat="server">
                <b style="font-size: 9px; color: Red">Enter wrong Date Format.Corret Format is DD-MM-YYYY</b>
            </div>
            <div id="divemptydata" style="display: none" runat="server">
                <b style="font-size: 9px; color: Red">Stop Name,Cash Limit and Date Can Not be Empty</b>
            </div>
        </div>
        <div id="divbulk" runat="server">
            <table width="100%">
                <tr>
                    <td style="height: 40px" width="30%">
                        <asp:FileUpload ID="FileUploadExcel" runat="server" />
                    </td>
                    <td style="width: 10%">
                        <asp:Label ID="lblfilename" runat="server" Text="" Font-Size="13px" Font-Names="Cambria"
                            Font-Bold="true" ForeColor="Red" Visible="false" Width="20%"></asp:Label>
                    </td>
                    <td style="height: 40px">
                        <asp:Button ID="btnUploadExcel" runat="server" Text="Upload Excel" OnClick="btnUploadExcel_Click" OnClientClick="ShowProgress();"/>&nbsp;&nbsp;<asp:LinkButton
                            ID="lnkDownload" runat="server" Text="Download Upload Format" Font-Underline="True"
                            ForeColor="#0066CC" OnClick="lnkDownload_Click"></asp:LinkButton>
                    </td>
                </tr>
            
            </table>
        </div>
        <div class="loading" align="center">
    Loading. Please wait.<br />
    <br />
    <img src="../Images/loader.gif" alt="" />
</div>
        <br />
        <div>
            <table width="100%" style="margin-left: 300px">
                <tr>
                    <td width="10%">
                        <div id="divcancel" runat="server">
                            <asp:Button ID="btncancel" runat="server" Text="Cancel" OnClick="btncancel_Click" />
                        </div>
                    </td>
                    <td align="left">
                        <div id="divsave" runat="server">
                            <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" OnClientClick="return ValidateBlankData();"
                                Width="7%" />
                        </div>
                    </td>
                </tr>
            </table>
            <table style="margin-right: 500px">
                <tr>
                    <td width="10%" align="left">
                        <div id="divbulckcancel" runat="server">
                            <asp:Button ID="btncancelbulck" runat="server" Text="Cancel" OnClick="btncancelbulck_Click" />
                        </div>
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <br />
        <div id="divgrdstop" runat="server">
            <table width="100%">
                <tr>
                    <td class="smlheading">
                        <asp:GridView ID="grvExcelData" runat="server" AutoGenerateColumns="False" CssClass="smlHeading">
                            <Columns>
                                <asp:BoundField DataField="BillTocustomer" HeaderText="Bill To Customer" />
                                <asp:BoundField DataField="stopname" HeaderText="Stop Name" />
                                <asp:BoundField DataField="NewCashLimit" HeaderText="Cash Limit" />
                                <asp:BoundField DataField="EffectiveDate" HeaderText="Effective Date" />
                                <asp:BoundField DataField="Reason" HeaderText="Reason" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
        <div id="divgrdbulck" runat="server">
            <table width="100%">
                <tr>
                    <td class="smlheading">
                        <asp:GridView ID="grvExcelDatab" runat="server" AutoGenerateColumns="False" CssClass="smlHeading">
                            <Columns>
                                <asp:BoundField DataField="BillTocustomer" HeaderText="Bill To Customer" />
                                <asp:BoundField DataField="stopname" HeaderText="Stop Name" />
                                <asp:BoundField DataField="NewCashLimit" HeaderText="Cash Limit" />
                                <asp:BoundField DataField="EffectiveDate" HeaderText="Effective Date" />
                                <asp:BoundField DataField="Reason" HeaderText="Reason" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <table cellspacing="10" cellpadding="0" border="0" style="margin-right: 900px">
                <tr>
                    <td colspan="6">
                        <asp:Label ID="Lblmsg" runat="server" Text="" Font-Size="13px" Font-Names="Cambria"
                            Font-Bold="true" ForeColor="Red" Visible="false" Width="100%"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Label ID="Lbltotalcount" runat="server" Text="" Font-Size="13px" Font-Names="Cambria"
                            Font-Bold="true" ForeColor="Red" Visible="false" Width="130%"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Label ID="lblUploadCount" runat="server" Text="" Font-Size="13px" Font-Names="Cambria"
                            Font-Bold="true" ForeColor="Red" Visible="false" Width="130%"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <table cellspacing="8" cellpadding="0" border="0" style="margin-right: 900px">
                <tr>
                    <td colspan="6">
                        <asp:Label ID="lblmsgb" runat="server" Text="" Font-Size="13px" Font-Names="Cambria"
                            Font-Bold="true" ForeColor="Red" Visible="false" Width="260%"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Label ID="lbltotalcountb" runat="server" Text="" Font-Size="13px" Font-Names="Cambria"
                            Font-Bold="true" ForeColor="Red" Visible="false" Width="130%"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Label ID="lblUploadCountb" runat="server" Text="" Font-Size="13px" Font-Names="Cambria"
                            Font-Bold="true" ForeColor="Red" Visible="false" Width="130%"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </fieldset>
</asp:Content>
