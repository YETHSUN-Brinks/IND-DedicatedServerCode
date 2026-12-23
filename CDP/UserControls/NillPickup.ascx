<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NillPickup.ascx.cs" Inherits="UserControls_NillPickup" %>
<%--<script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>

<script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>

<script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>

<script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
<script src="../Jquery/jquery-1.4.2.min.js" type="text/javascript"></script>--%>

<link type="text/css" href="../Css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" />
<%--<script type="text/javascript" src="../jquery/jquery-1.7.2.min.js"></script>
<script type="text/javascript" src="../jquery/jquery-ui-1.8.19.custom.min.js"></script>
<script type="text/javascript" src ="../jquery/jquery.ui.timepicker.js"></script>--%>
<script type ="text/javascript" >
    function CheckGridBurial()
    { }
    function CheckGridSelected()
    { }
    function CheckGridBurialSelected()
    { }
   
    function updateamt()
    { }
    function pageLoad() {


        $(function () {

            $('.CheckAlpha').blur(function (e) {
                //alert($.isNumeric($(this).val()));
                if ($.isNumeric($(this).val()) == false) {
                    $(this).val("");
                    //alert("444");
                }
            });
        });

        // AlphaNumeric Validation
        $(function () {
            $('.IsAlphaNumeric').keypress(function (e) {
                if (e.shiftKey || e.ctrlKey || e.altKey) {
                    //e.preventDefault();
                    return false;
                } else {
                    var key = e.keyCode;
                    if (!((key == 8) || (key == 32) || (key == 46) || (key >= 35 && key <= 40) || (key >= 65 && key <= 90) || (key >= 48 && key <= 57) || (key >= 96 && key <= 105))) {
                        //e.preventDefault();
                        return false;
                    }

                }
            });
        });


        // Digit Validation
        $(function () {
            $('.AllowNumber').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    //   $('#errmsg2').html("Digits Only").show().fadeOut("slow");
                    return false;
                }

            });
        });
//        $(function () {
//            $('#<%=txtDepSipNo_NillPickup.ClientID %>').keypress(function (e) {
//                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

//                    return false;
//                }
//            });
//        });
        $(function () {
            $('#<%=txtScratchNo_NillPickup.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });
        $(function () {
            $('#<%=txtChallanNo_NillPickup.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });
        $(function () {
            $('#<%=txtSealNo_NillPickup.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });
        $(function () {
            $('#<%=txtUniqueCode_NillPickUp.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });
    }
</script>
<table width = "100%"  >

<tr style="background:#E3F9F9">
<td valign ="bottom" >Dep-Slip No : <font color="red">*</font></td>
<td valign ="bottom">Scratch Card No :<font color="red">*</font></td>
<td valign ="bottom">Challan No :</td>
<td valign ="bottom">Seal No :</td>
<td valign ="bottom">Reason : <font color="red">*</font></td>
<td valign ="bottom">Remarks : <font color="red">*</font></td>
<td valign ="bottom">Unique Code :</td>
<td></td>
</tr>
<tr style="background:#E3F9F9">
<td valign ="top"><asp:TextBox ID="txtDepSipNo_NillPickup"  runat="server" 
        Width="100px"></asp:TextBox></td>
<td valign ="top"> <asp:TextBox ID="txtScratchNo_NillPickup" class="AllowNumber" Width="100px" runat="server"></asp:TextBox></td>
<td valign ="top"> <asp:TextBox ID="txtChallanNo_NillPickup" class="AllowNumber" Width="100px" runat="server"></asp:TextBox></td>
<td valign ="top"> <asp:TextBox ID="txtSealNo_NillPickup" class="AllowNumber" Width="100px" runat="server"></asp:TextBox></td>
<td valign ="top">
    <asp:DropDownList ID="ddl_Reason_NillPickup" Width ="100px" runat="server">
    </asp:DropDownList>
</td>
<td valign ="top"> <asp:TextBox ID="txtRemarks_NillPickup" TextMode ="MultiLine"  runat="server"></asp:TextBox></td>
<td valign ="top"><asp:TextBox ID="txtUniqueCode_NillPickUp" Width="100px" runat="server"></asp:TextBox></td>
<td valign ="top">
    <asp:Button ID="btnSave_nillPickup" runat="server" Text="Save" Width="65px" 
        onclick="btnSave_nillPickup_Click" /></td>
    <td></td>
</tr>
</table>