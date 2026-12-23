<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editbranchemployees1"
    MasterPageFile="~/MPBASSMain.master" CodeFile="editbranchemployees.aspx.vb" %>

<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <script src="../../../Js/jquery1.8.3.js" type="text/javascript"></script>
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Employee Master<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Edit Employee Details</font>

</asp:Content>



<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.4/jquery.min.js" type="text/javascript"></script>
    <script src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/jquery-ui.min.js" type="text/javascript"></script>
    <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css" rel="Stylesheet" type="text/css" />

    <style type="text/css">
        .listbox {
            margin-top: -1px;
            margin-left: -20px;
            list-style-type: none !important;
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {
            //debugger;

            $("#<%=txtEmployeeCode.ClientID%>").autocomplete({

                source: function (request, response) {
                    $.ajax({

                        url: '<%=ResolveUrl("~/management/branch/bemp/editbranchemployees.aspx/GetemployeeCode")%>',
                    data: "{ 'prefixText': '" + request.term + "'}",
                    dataType: "json",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    success: function (data) {
                        response($.map(data.d, function (item) {
                            return {

                                label: item,
                                val: item.split('-')[0]
                            }
                        }))
                    },
                    error: function (response) {
                        alert(response.responseText);
                    },
                    failure: function (response) {
                        alert(response.responseText);
                    }
                });
            },
                select: function (e, i) {

                    //alert(i.item.val);

                    $('#<%=txtlname.ClientID%>').val("");
                    $('#<%=txtmname.ClientID%>').val("");

                    $.ajax({

                        url: '<%=ResolveUrl("~/management/branch/bemp/editbranchemployees.aspx/GetemployeedetailsfromEmployeecode")%>',
                        data: "{ 'EMPcode': '" + i.item.val + "'}",
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {

                            var result = data.d[0]
                          
                            $('#<%=txtfname.ClientID%>').val(result.split('-')[0]);                             
                            $('#<%=txtfname.ClientID%>').attr("disabled", "disabled");
                            $('#<%=txtfname.ClientID%>').css("background-color", "WhiteSmoke");
                            
                            $('#<%=txtlname.ClientID%>').attr("disabled", "disabled");
                            $('#<%=txtlname.ClientID%>').css("background-color", "WhiteSmoke");
                            
                            $('#<%=txtmname.ClientID%>').attr("disabled", "disabled");
                            $('#<%=txtmname.ClientID%>').css("background-color", "WhiteSmoke");

                            $("#<%=txtdateofbirth.ClientID%>").val(result.split('-')[1]);
                            $("#<%=txtdateofbirth.ClientID%>").attr("disabled", "disabled");
                            $('#<%=txtdateofbirth.ClientID%>').css("background-color", "WhiteSmoke");

                            $("#<%=txtdateofjoin.ClientID%>").val(result.split('-')[2]);
                            $("#<%=txtdateofjoin.ClientID%>").attr("disabled", "disabled");
                            $('#<%=txtdateofjoin.ClientID%>').css("background-color", "WhiteSmoke");


                        },
                        error: function (response) {
                            alert(response.responseText);
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        }
                    });





               <%-- $("#<%=hfCustomerId.ClientID %>").val(i.item.val);
                $("#<%=hfCustomerName.ClientID %>").val(i.item.value);
                $("[id*=btnSubmit]").click();--%>
                },
                minLength: 1
            });

        });
    </script>






    <script type="text/javascript" language="javascript">


        //document.getElementById("#txtemployeecode").keypress(function (e) {
        //    alert(trB);
        //        $(this).val($(this).val().replace(/[^0-9\.]/g, ''));
        //        if ((event.which != 46 || $(this).val().indexOf('.') != -1) && (event.which < 48 || event.which > 57)) {
        //            $("#errmsg").html("Enter Numbers Only").show().fadeOut("slow");
        //            return false;
        //        }
        //    });


        function GetValidDate(objbirth, objjoin) {

            if (ValidateRole() == true) {
                var sysdate = new Date();
                var sysdate1 = new Date();

                var birthdate = objbirth.value;
                var joindate = objjoin.value;

                var birthval = birthdate.split('/');
                sysdate.setFullYear(birthval[2], (birthval[1] - 1), birthval[0]);

                var joinval = joindate.split('/');
                sysdate1.setFullYear(joinval[2], (joinval[1] - 1), joinval[0]);
                //alert(joinval);

                var firstYear = sysdate.getFullYear();
                var secondYear = sysdate1.getFullYear();
                var years = secondYear - firstYear;
                //alert(years);
                if (years < 18) {
                    alert("Year difference should be greater than 18 Years");
                    return false;
                }
            } else { alert("Please select at least one role."); return false; }
            if (Page_ClientValidate() == true) { return true; }
            else { return false; }
        }


        function ValidateRole() {
            var chkBoxList = document.getElementById("ctl00_CPH2_pnlrole");
            var chkBoxCount = chkBoxList.getElementsByTagName("input");
            var retflag;

            for (var i = 0; i < chkBoxCount.length; i++) {

                if (chkBoxCount[i].checked == true) {
                    retflag = true;
                    break;
                } else { retflag = false; }
            }

            if (retflag == true) {
                return true;
            }
            else {
                return false;
            }
            if (Page_ClientValidate() == true) { return true; }
            else { return false; }
        }


        function GetNARole() {
            var chkna = document.getElementById("ctl00_CPH2_chkna")
            if (chkna.checked == true) {
                var chkloader = document.getElementById("ctl00_CPH2_chkloader");
                var chkgunman = document.getElementById("ctl00_CPH2_chkgunman");
                var chkdriver = document.getElementById("ctl00_CPH2_chkdriver");
                var chkSorter = document.getElementById("ctl00_CPH2_chkSorter");
                var chkMIS = document.getElementById("ctl00_CPH2_chkMIS");
                var chkOthers = document.getElementById("ctl00_CPH2_chkOthers");
                var chkatmo = document.getElementById("ctl00_CPH2_chkatmo");
                var chkUnarmed = document.getElementById("ctl00_CPH2_chkUnArmedGuard");
		var chkauditor = document.getElementById("ctl00_CPH2_chkAuditor");

                chkloader.checked = false;
                chkgunman.checked = false;
                chkdriver.checked = false;
                chkSorter.checked = false;
                chkMIS.checked = false;
                chkOthers.checked = false;
                chkatmo.checked = false;
                chkUnarmed.checked = false;
		chkauditor.checked = false; 
            }

        }


        function GetOtherRole() {
            var chkloader = document.getElementById("ctl00_CPH2_chkloader");
            var chkgunman = document.getElementById("ctl00_CPH2_chkgunman");
            var chkdriver = document.getElementById("ctl00_CPH2_chkdriver");
            var chkSorter = document.getElementById("ctl00_CPH2_chkSorter");
            var chkMIS = document.getElementById("ctl00_CPH2_chkMIS");
            var chkOthers = document.getElementById("ctl00_CPH2_chkOthers");
            var chkatmo = document.getElementById("ctl00_CPH2_chkatmo");
            var chkUnarmed = document.getElementById("ctl00_CPH2_chkUnArmedGuard");
            var chkna = document.getElementById("ctl00_CPH2_chkna");
	    var chkauditor = document.getElementById("ctl00_CPH2_chkAuditor"); 

            if (chkatmo.checked == true || chkloader.checked == true || chkgunman.checked == true || chkdriver.checked == true || chkSorter.checked == true || chkMIS.checked == true || chkUnarmed.checked == true || chkOthers.checked == true || chkauditor.checked==true) {
                chkna.checked = false;
            }


        }


        function lbsubmit_onclick() {

        }

    </script>


    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <tr runat="server" id="TrOnOffRole">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Employee Type <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:RadioButton ID="RdoOnRole" Checked="true" AutoPostBack="true" class="normalTextSmallerBold"
                    GroupName="GrpRdoEmp" runat="server" Text="On Roll" />
                <asp:RadioButton ID="RdoOffRole" AutoPostBack="true" class="normalTextSmallerBold"
                    GroupName="GrpRdoEmp" runat="server" Text="Off Roll" />
            </td>
        </tr>
        <tr id="TrAegency" runat="server">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Agency <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlagency" runat="server" CssClass="fr2" DataValueField="agencyid"
                    DataTextField="agencyname" AutoPostBack="true">
                </asp:DropDownList>
                &nbsp; <a href="javascript:GetUrl('../../agency/editagencymas.aspx?flg=1&amp;su=')">
                    <img alt="Add New Agency" src="../../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="ddlagency"
                    MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select AGENCY " Type="integer"
                    Display="Dynamic" CssClass="normalTextSmaller"></asp:RangeValidator>
            </td>
        </tr>
        <tr id="trBranch" runat="server">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" id="tdBranch" runat="server">
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="true" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname">
                </asp:DropDownList>
                &nbsp; <a href="javascript:GetUrl('../branch/editbranch.aspx?flg=3&amp;su=')">
                    <img alt="Add New Branch" src="../../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rngddlbranch" runat="server" ControlToValidate="ddlbranch"
                    MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Branch " Type="integer"
                    Display="Dynamic" CssClass="normalTextSmaller"></asp:RangeValidator>
            </td>
        </tr>

        <tr runat="server" id="Tr1">
            <td valign="top" align="left" width="25%">
                <span id="spanEmpname" runat="server" visible="false" class="normalTextSmallerBold">Employee Name <font
                    color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <%--  <asp:DropDownList ID="ddlEmployeename" runat="server" AutoPostBack="true" CssClass="fr2">
                </asp:DropDownList>--%>
                <ig:WebDropDown ID="ddlEmployeename" runat="server" Width="250px" ValueField="employeecode"
                    TextField="Employee Code With Name" AutoFilterQueryType="Contains" EnableAutoFiltering="Client"
                    AutoPostBackFlags-SelectionChanged="On" AutoPostBackFlags-ValueChanged="Off"
                    AutoSelectOnMatch="false">
                    <AutoPostBackFlags SelectionChanged="On"></AutoPostBackFlags>
                    <DropDownItemBinding TextField="Employee Code With Name" ValueField="employeecode"></DropDownItemBinding>
                </ig:WebDropDown>
                <%-- <asp:RangeValidator ID="RangeValidator3" MinimumValue="1" MaximumValue="9999999"
                    runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Employee Name"
                    ControlToValidate="ddlEmployeename"></asp:RangeValidator>--%>
                <%--<ajax:ListSearchExtender ID ="lseEmployeename" runat ="server" TargetControlID ="ddlEmployeename" PromptText ="Search Employee" ></ajax:ListSearchExtender>--%>
            </td>
        </tr>


      

        <tr runat="server" id="TrEmpCode">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Employee Code <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" id="tdEmpCode" runat="server">

                <asp:DropDownList ID="ddlEmployeeCode" runat="server" AutoPostBack="true" DataValueField="employeecode"
                    DataTextField="EmployeeCodeWithName" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="refddlemployeeCode" MinimumValue="0" MaximumValue="9999999"
                    runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Employee Code"
                    ControlToValidate="ddlEmployeeCode"></asp:RangeValidator>


                <%--Ajax Search--%>

                <asp:TextBox ID="txtEmployeeCode" runat="server" CssClass="fr2" Width="250px" Visible="false"></asp:TextBox>

                <%--  <ajax:AutoCompleteExtender ID="txtEmployeeCode_AutoCompleteExtender" runat="server" DelimiterCharacters="" CompletionListCssClass="listbox"
                    Enabled="True" ServiceMethod="GetemployeeCode" MinimumPrefixLength="1" EnableCaching="true" EnableViewState="true"
                    TargetControlID="txtEmployeeCode">
                </ajax:AutoCompleteExtender>--%>

                <%--Ajax Search--%>

                <%-- <asp:TextBox ID="txtemployeecode" runat="server" MaxLength="6" CssClass="fr2"></asp:TextBox>

                <asp:CheckBox ID="IsEmpCode" class="normalTextSmallerBold" AutoPostBack="true" runat="server" 
                    Text="Is Employee Code not Generated in People Strong" OnCheckedChanged="IsEmpCode_CheckedChanged" />

                <asp:RegularExpressionValidator ErrorMessage="Please enter Numeric Value Only" ControlToValidate="txtemployeecode" CssClass="normalTextSmaller"
                    runat="server" ValidationExpression="^[0-9]*$" />

                <asp:RequiredFieldValidator ID="reqempcode" runat="server" ControlToValidate="txtemployeecode"
                    ErrorMessage="Please enter Employee Code" Display="Dynamic" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                &nbsp;--%>

                
            </td>

        </tr>
        <tr runat="server" id="TrFirstname">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">First Name <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtfname" runat="server" MaxLength="50" Width="250px" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" ControlToValidate="txtfname"
                    ErrorMessage="Please enter Employee First Name" Display="Dynamic" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr runat="server" id="TrMiddleName">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Middle Name <font color="red"><b></b></font>
                </span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtmname" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr runat="server" id="TrLastName">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Last Name </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtlname" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="Rftxtlname" runat="server" ControlToValidate="txtlname"
                    ErrorMessage=" Please enter Employee Last Name" Display="Dynamic" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr runat="server" id="TrDesg">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Designation <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddldes" runat="server" AutoPostBack="true" DataValueField="employeetypeid"
                    DataTextField="employeetype" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="rvhu" MinimumValue="1" MaximumValue="9999999" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Designation"
                    ControlToValidate="ddldes"></asp:RangeValidator>
            </td>
        </tr>
        <tr runat="server" id="TrSubDesg">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Sub Designation <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddldesig" runat="server" DataValueField="employeetypeid" DataTextField="employeetype"
                    CssClass="fr2">
                </asp:DropDownList>
                <%--  &nbsp;<a href="javascript:GetUrl('../dsgn/editdsgn.aspx?flg=3&amp;su=')"><img src="../../../images/new.gif"
                    border="0" alt="Add New Designation"></a>--%>
                <asp:RangeValidator ID="Rangevalidator1" MinimumValue="1" MaximumValue="9999999"
                    runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Designation"
                    ControlToValidate="ddldesig"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Role <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:Panel runat="server" ID="pnlrole">
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td width="9%" style="display: none">
                                <asp:CheckBox ID="chkna" runat="server" CssClass="normalTextSmallerBold" Text="N/A" />
                            </td>
                            <td width="13%">
                                <asp:CheckBox ID="chkatmo" runat="server" CssClass="normalTextSmallerBold" Text="Atm Officer" />
                            </td>
                            <td width="8%">
                                <asp:CheckBox ID="chkloader" runat="server" CssClass="normalTextSmallerBold" Text="Loader" />
                            </td>
                            <td width="10%">
                                <asp:CheckBox ID="chkgunman" runat="server" CssClass="normalTextSmallerBold" Text="Gunman" />
                            </td>
                            <td width="10%">
                                <asp:CheckBox ID="chkdriver" runat="server" CssClass="normalTextSmallerBold" Text="Driver" />
                            </td>
                            <td width="8%">
                                <asp:CheckBox ID="chkSorter" runat="server" CssClass="normalTextSmallerBold" Text="Sorter" />
                            </td>
                            <td width="8%">
                                <asp:CheckBox ID="chkMIS" runat="server" CssClass="normalTextSmallerBold" Text="MIS" />
                            </td>

                            <td width="15%">
                                <asp:CheckBox ID="chkUnArmedGuard" runat="server" CssClass="normalTextSmallerBold" Text="Unarmed Guard" />
                            </td>
			   <%-- </td>--%>
                               <td width="10%">
                                <asp:CheckBox ID="chkAuditor" runat="server" CssClass="normalTextSmallerBold" Text="Auditor" /> 
                            </td>
                            <td width="16%">
                                <asp:CheckBox ID="chkOthers" runat="server" CssClass="normalTextSmallerBold" Text="Back Office" />
                            </td>
                        </tr>
                        <tr>
                            <td width="9%">
                                <asp:CheckBox ID="chkVaultOfficer" runat="server" CssClass="normalTextSmallerBold" Text="Vault Officer" />
                            </td>
                            <td width="13%">
                                <asp:CheckBox ID="chkCashier" runat="server" CssClass="normalTextSmallerBold" Text="Cashier" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Status <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlstatus" runat="server" CssClass="fr2" DataTextField="statusname"
                    DataValueField="statusid" Enabled="False">
                </asp:DropDownList>
                &nbsp;<a href="javascript:GetUrl('../../general/status/editstatus.aspx?flg=3&amp;su=')"><img
                    src="../../../images/new.gif" border="0" alt="Add New Status"></a>
                <asp:RangeValidator ID="rngddlstatus" MinimumValue="1" MaximumValue="9999999" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Status"
                    ControlToValidate="ddlstatus"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Personal Telephone No<font color="red"><b></b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtpersonalno" runat="server" MaxLength="25" CssClass="fr2"></asp:TextBox>
            </td>
            <tr>
                <td valign="top" align="left" width="25%">
                    <asp:Label ID="Label1" runat="server" CssClass="normalTextSmallerBold" Text="Date of Joining"></asp:Label><span
                        class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtdateofjoin" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator4" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                        ErrorMessage="Please enter Date of Join" ControlToValidate="txtdateofjoin"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                            ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please enter proper Date of Join Ex. 01/02/2005"
                            ControlToValidate="txtdateofjoin" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>
            </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Date of Birth"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtdateofbirth" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator26" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter Date of Birth" ControlToValidate="txtdateofbirth"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper Date of Birth Ex. 01/02/2005"
                        ControlToValidate="txtdateofbirth" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr runat="server" id="TrGadRqrd" visible="false">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Is Apac Account Required<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:CheckBox ID="ChkGADRequired" class="normalTextSmallerBold" runat="server" />
            </td>
        </tr>
        <tr runat="server" id="TrApacUserId" visible="false">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Apac Account User ID<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="TxtApacUserID" CssClass="fr2" MaxLength="15" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" MaxLength="250" CssClass="fr2" TextMode="MultiLine"
                    Rows='4' Width='320'></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:TextBox>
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
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"
                        Text="Please select Vendor Name"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
                        Text="Please select Product Name"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">&nbsp;
                        </td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                accesskey="s" onclick="return lbsubmit_onclick()">&nbsp;
                                <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
                                    accesskey="e">&nbsp;
                                <asp:Button ID="lbapprove" Text='Approve &amp; Submit' runat="server"></asp:Button>
                            <asp:Button ID="lbapprovee" Text='Approve &amp; Exit' runat="server"></asp:Button>
                            <asp:Button ID="btnreject" Text="Reject" runat="server"></asp:Button>
                            <input type="button" value="Cancel" runat="server" accesskey="c" id="btnclose" name="btnclose">
                        </td>
                        <td>&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" ForeColor="Red" Font-Size="Medium" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;
            </td>
        </tr>

        <tr>
            <td valign="top" colspan="6">

                <span class="normalTextSmaller"><font color="red"><b>*</b></font><font color="red">  Employee Code is not yet created in HR. Please get in touch with Regional HR to know the status.</font> </span>&nbsp;

            </td>
        </tr>


        <tr>
            <td valign="top" colspan="2" align="left">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
