<%@ Control Language="C#" AutoEventWireup="true"  CodeFile="Pickup_NB.ascx.cs" Inherits="UserControls_Pickup_NB" %>
<%@ Register Src="~/UserControls/HeaderDetails.ascx" TagName="HeaderDetails" TagPrefix="UHD" %>
<%--<script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>
<script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
<script src="../Jquery/jquery-1.4.2.min.js" type="text/javascript"></script>--%>
<link type="text/css" href="../Css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" />
<%--
<script type="text/javascript" src="../jquery/jquery-1.7.2.min.js"></script>
<script type="text/javascript" src="../jquery/jquery-ui-1.8.19.custom.min.js"></script>
<script type="text/javascript" src="../jquery/jquery.ui.timepicker.js"></script>--%>
<script  language="javascript" type="text/javascript">

    //    function CheckAmount() {
    //        var a1 = document.getElementById('<%=txtdsnoteamt.ClientID %>');
    //        var a2 = document.getElementById('lblDiff');
    //        alert("hhh000" + a2.value);
    //        if ( parseInt(a1.value) > parseInt(a2.value)) {

    //            alert('Discrepancy amount and Toal amount should be equal');
    //            return false;
    //        }
    //        else {
    //            return true;
    //        }
    //    }\
//    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
//    function EndRequestHandler(sender, args) {
//        if (args.get_error() != undefined) {
//            args.set_errorHandled(true);
//        }
//    }
    function settext(val1) {

        var li = val1.lastIndexOf('\\');
        if (li >= 0 && li <= val1.length - 1) {
            var mySplitResult = val1.substring(val1.lastIndexOf('\\') + 1);
            document.getElementById('<%= listofimage.ClientID %>').value = mySplitResult;

        }
    }

    function SetDatePicker() {
        $("[id$=DiscrFromDate]").datepicker({
            dateFormat: "dd/mm/yy",
            showOn: "button",
            buttonImage: "../Images/calendar.png",
            buttonImageOnly: true

        });
    }
    function CheckGridSelected() {


        $(function () {


            $("[id$=gridDiscrPickups] input[id$='txt_THOUSAND']").change(function () {

                var remaining_amount = parseInt($(this).parent("td").parent("tr").find(".txtclass0").text());
                var tot = parseInt($(this).parent("td").parent("tr").find(".txtclass1000").val()) * 1000 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass500").val()) * 500 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass100").val()) * 100 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass50").val()) * 50 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass20").val()) * 20 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass10").val()) * 10 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass5").val()) * 5 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass2").val()) * 2 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass1").val()) * 1;
                //alert(tot);
                // alert(remaining_amount);
                if (parseInt(tot) > parseInt(remaining_amount)) {
                    alert('Amount cannot be greater than remaining amount');
                    $(this).parent("td").parent("tr").find(".txtclass1000").val(0);

                }

            });

            $("[id$=gridDiscrPickups] input[id$='txt_FIVEHUNDRED']").change(function () {

                var remaining_amount = parseInt($(this).parent("td").parent("tr").find(".txtclass0").text());
                var tot = parseInt($(this).parent("td").parent("tr").find(".txtclass1000").val()) * 1000 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass500").val()) * 500 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass100").val()) * 100 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass50").val()) * 50 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass20").val()) * 20 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass10").val()) * 10 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass5").val()) * 5 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass2").val()) * 2 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass1").val()) * 1;
                //alert(tot);
                // alert(remaining_amount);
                if (parseInt(tot) > parseInt(remaining_amount)) {
                    alert('Amount cannot be greater than remaining amount');
                    $(this).parent("td").parent("tr").find(".txtclass500").val(0);
                }
            });
            $("[id$=gridDiscrPickups] input[id$='txt_HUNDRED']").change(function () {

                var remaining_amount = parseInt($(this).parent("td").parent("tr").find(".txtclass0").text());
                var tot = parseInt($(this).parent("td").parent("tr").find(".txtclass1000").val()) * 1000 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass500").val()) * 500 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass100").val()) * 100 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass50").val()) * 50 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass20").val()) * 20 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass10").val()) * 10 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass5").val()) * 5 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass2").val()) * 2 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass1").val()) * 1;
                //alert(tot);
                // alert(remaining_amount);
                if (parseInt(tot) > parseInt(remaining_amount)) {
                    alert('Amount cannot be greater than remaining amount');
                    $(this).parent("td").parent("tr").find(".txtclass100").val(0);
                }
            });
            $("[id$=gridDiscrPickups] input[id$='txt_FIFTY']").change(function () {

                var remaining_amount = parseInt($(this).parent("td").parent("tr").find(".txtclass0").text());
                var tot = parseInt($(this).parent("td").parent("tr").find(".txtclass1000").val()) * 1000 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass500").val()) * 500 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass100").val()) * 100 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass50").val()) * 50 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass20").val()) * 20 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass10").val()) * 10 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass5").val()) * 5 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass2").val()) * 2 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass1").val()) * 1;
                //alert(tot);
                // alert(remaining_amount);
                if (parseInt(tot) > parseInt(remaining_amount)) {
                    alert('Amount cannot be greater than remaining amount');
                    $(this).parent("td").parent("tr").find(".txtclass50").val(0);
                }
            });
            $("[id$=gridDiscrPickups] input[id$='txt_TWENTY']").change(function () {

                var remaining_amount = parseInt($(this).parent("td").parent("tr").find(".txtclass0").text());
                var tot = parseInt($(this).parent("td").parent("tr").find(".txtclass1000").val()) * 1000 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass500").val()) * 500 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass100").val()) * 100 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass50").val()) * 50 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass20").val()) * 20 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass10").val()) * 10 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass5").val()) * 5 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass2").val()) * 2 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass1").val()) * 1;
                //alert(tot);
                // alert(remaining_amount);
                if (parseInt(tot) > parseInt(remaining_amount)) {
                    alert('Amount cannot be greater than remaining amount');
                    $(this).parent("td").parent("tr").find(".txtclass20").val(0);
                }
            });
            $("[id$=gridDiscrPickups] input[id$='txt_TEN']").change(function () {

                var remaining_amount = parseInt($(this).parent("td").parent("tr").find(".txtclass0").text());
                var tot = parseInt($(this).parent("td").parent("tr").find(".txtclass1000").val()) * 1000 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass500").val()) * 500 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass100").val()) * 100 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass50").val()) * 50 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass20").val()) * 20 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass10").val()) * 10 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass5").val()) * 5 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass2").val()) * 2 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass1").val()) * 1;
                //alert(tot);
                // alert(remaining_amount);
                if (parseInt(tot) > parseInt(remaining_amount)) {
                    alert('Amount cannot be greater than remaining amount');
                    $(this).parent("td").parent("tr").find(".txtclass10").val(0);
                }
            });
            $("[id$=gridDiscrPickups] input[id$='txt_FIVE']").change(function () {

                var remaining_amount = parseInt($(this).parent("td").parent("tr").find(".txtclass0").text());
                var tot = parseInt($(this).parent("td").parent("tr").find(".txtclass1000").val()) * 1000 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass500").val()) * 500 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass100").val()) * 100 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass50").val()) * 50 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass20").val()) * 20 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass10").val()) * 10 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass5").val()) * 5 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass2").val()) * 2 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass1").val()) * 1;
                //alert(tot);
                // alert(remaining_amount);
                if (parseInt(tot) > parseInt(remaining_amount)) {
                    alert('Amount cannot be greater than remaining amount');
                    $(this).parent("td").parent("tr").find(".txtclass5").val(0);
                }
            });
            $("[id$=gridDiscrPickups] input[id$='txt_TWO']").change(function () {

                var remaining_amount = parseInt($(this).parent("td").parent("tr").find(".txtclass0").text());
                var tot = parseInt($(this).parent("td").parent("tr").find(".txtclass1000").val()) * 1000 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass500").val()) * 500 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass100").val()) * 100 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass50").val()) * 50 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass20").val()) * 20 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass10").val()) * 10 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass5").val()) * 5 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass2").val()) * 2 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass1").val()) * 1;
                //alert(tot);
                // alert(remaining_amount);
                if (parseInt(tot) > parseInt(remaining_amount)) {
                    alert('Amount cannot be greater than remaining amount');
                    $(this).parent("td").parent("tr").find(".txtclass2").val(0);
                }
            });
            $("[id$=gridDiscrPickups] input[id$='txt_ONE']").change(function () {

                var remaining_amount = parseInt($(this).parent("td").parent("tr").find(".txtclass0").text());
                var tot = parseInt($(this).parent("td").parent("tr").find(".txtclass1000").val()) * 1000 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass500").val()) * 500 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass100").val()) * 100 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass50").val()) * 50 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass20").val()) * 20 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass10").val()) * 10 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass5").val()) * 5 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass2").val()) * 2 +
                            parseInt($(this).parent("td").parent("tr").find(".txtclass1").val()) * 1;
                //alert(tot);
                // alert(remaining_amount);
                if (parseInt(tot) > parseInt(remaining_amount)) {
                    alert('Amount cannot be greater than remaining amount');
                    $(this).parent("td").parent("tr").find(".txtclass1").val(0);

                }
            });
        });
        $(document).ready(function () {

            $("[id$=GridSelected] input[id*='CheckAllSelected']").click(function () {
                //  alert("gG");
                // alert($('[id$=GridSelected] tr').length);
                for (var i = 0; $('[id$=GridSelected] tr').length > i; i = i + 1) {
                    $("[id$=GridSelected] tbody  tr:eq(" + i + ") input[id*='CheckRowSelected']:checkbox").attr("checked", $(this).is(':checked'));

                }

            });
        });

        
        $(document).ready(function () {

            $("[id$=GridMoveCC] input[id*='CheckAllMove']").click(function () {
                //  alert("gG");
                // alert($('[id$=GridSelected] tr').length);
                for (var i = 0; $('[id$=GridMoveCC] tr').length > i; i = i + 1) {
                    $("[id$=GridMoveCC] tbody  tr:eq(" + i + ") input[id*='CheckRowMove']:checkbox").attr("checked", $(this).is(':checked'));

                }

            });
        });



        $(document).ready(function () {

            $("[id$=gridDiscrPickups] input[id*='CheckAllDiscr']").click(function () {
                //  alert("gG");
                // alert($('[id$=GridSelected] tr').length);
                for (var i = 0; $('[id$=gridDiscrPickups] tr').length > i; i = i + 1) {
                    $("[id$=gridDiscrPickups] tbody  tr:eq(" + i + ") input[id*='CheckRowDiscr']:checkbox").attr("checked", $(this).is(':checked'));

                }

            });
        });

        $(document).ready(function () {

            $("[id$=gridDiscrSelected] input[id*='CheckAllSelected_Dis']").click(function () {
                //  alert("gG");
                // alert($('[id$=GridSelected] tr').length);
                for (var i = 0; $('[id$=gridDiscrSelected] tr').length > i; i = i + 1) {
                    $("[id$=gridDiscrSelected] tbody  tr:eq(" + i + ") input[id*='CheckRowSelected_Dis']:checkbox").attr("checked", $(this).is(':checked'));

                }

            });
        });


    }

    function CheckGridBurialSelected() {

        $(document).ready(function () {
            // alert("gG");
            $("[id$=GrdBurialSelected] input[id*='CheckAllBurSelected']").click(function () {
               // alert("gG");
                // alert($('[id$=GridSelected] tr').length);
                for (var i = 0; $('[id$=GrdBurialSelected] tr').length > i; i = i + 1) {
                    $("[id$=GrdBurialSelected] tbody  tr:eq(" + i + ") input[id*='CheckRowBurSelected']:checkbox").attr("checked", $(this).is(':checked'));

                }

            });
        });
    }

    function CheckGridBurial() {

        $(document).ready(function () {

            $("[id$=GridBurial] input[id*='CheckAll']").click(function () {
                //alert("kk");
                // alert($('[id$=GridBurial]  tr').length);
                for (var i = 0; $('[id$=GridBurial]  tr').length > i; i = i + 1) {
                    // alert("kk");
                    $("[id$=GridBurial] tbody  tr:eq(" + i + ") input[id*='CheckRow']:checkbox").attr("checked", $(this).is(':checked'));

                }

            });
        });
    }

    function CallCodeBehind1() {
        PageMethods.FillRightGrid('atul', OnSucess);
    }
    function OnSucess(response, userContext, methodName) {

        alert(response);
    }

    function getpage(dailyrunstopid, imgpath) {

        // this will make a child page popup 
        //alert(dailyrunstopid);
        window.open("StopImageWindow.aspx?dailystopid=" + dailyrunstopid + "&imgpath=" + imgpath, "MyWindow", "height=375,width=350");


        $(function () {
            $('[id$=depslipPopup]').show();
        });
    }

    function updateamt() {

        //        $(function () {
        //            var dsn1000m = 0, dsn500m = 0, dsn100m = 0, dsn50m = 0, dsn20m = 0, dsn10m = 0, dsn5m = 0, dsn2m = 0, dsn1m = 0;

        var dsn2000m = document.getElementById('<%=Text2000M.ClientID %>');
        var dsn1000m = document.getElementById('<%=Text1000M.ClientID %>');
        var dsn500m = document.getElementById('<%=Text500M.ClientID %>');
        var dsn100m = document.getElementById('<%=Text100M.ClientID %>');
        var dsn50m = document.getElementById('<%=Text50M.ClientID %>');
        var dsn20m = document.getElementById('<%=Text20M.ClientID %>');
        var dsn10m = document.getElementById('<%=Text10M.ClientID %>');
        var dsn5m = document.getElementById('<%=Text5M.ClientID %>');
        var dsn2m = document.getElementById('<%=Text2M.ClientID %>');
        var dsn1m = document.getElementById('<%=Text1M.ClientID %>');
        //                  
        //            alert('kk');
        //            alert($('#<%=Text1000M.ClientID %>').val());
        //            if ($('#<%=Text1000M.ClientID %>').val() != "") {
        //                dsn1000m = $('#<%=Text1000M.ClientID %>').val();
        //                alert(dsn1000m);
        //            }
        //            if ($('#<%=Text500M.ClientID %>').val() != "") {
        //                dsn1000m = $('#<%=Text500M.ClientID %>').val();
        //            }

        //            if ($('#<%=Text100M.ClientID %>').val() != "") {
        //                dsn1000m = $('#<%=Text100M.ClientID %>').val();
        //            }

        //            if ($('#<%=Text50M.ClientID %>').val() != "") {
        //                dsn1000m = $('#<%=Text50M.ClientID %>').val();
        //            }

        //            if ($('#<%=Text20M.ClientID %>').val() != "") {
        //                dsn1000m = $('#<%=Text20M.ClientID %>').val();
        //            }

        //            if ($('#<%=Text10M.ClientID %>').val() != "") {
        //                dsn1000m = $('#<%=Text10M.ClientID %>').val();
        //            }

        //            if ($('#<%=Text5M.ClientID %>').val() != "") {
        //                dsn1000m = $('#<%=Text5M.ClientID %>').val();
        //            }

        //            if ($('#<%=Text2M.ClientID %>').val() != "") {
        //                dsn1000m = $('#<%=Text1000M.ClientID %>').val();
        //            }

        //            if ($('#<%=Text1000M.ClientID %>').val() != "") {
        //                dsn1000m = $('#<%=Text1M.ClientID %>').val();
        //            }

        //            $('#<%=TextBoxMAmt.ClientID %>').val(dsn1000m * 1000 + dsn500m * 500 + dsn100m * 100 + dsn50m * 50 + dsn20m * 20 + dsn10m * 10 + dsn5m * 5 + dsn2m * 2 + dsn1m * 1);
        //            alert($('#<%=TextBoxMAmt.ClientID %>').val());
        //        });
        var TextBoxMAmt = document.getElementById('<%=TextBoxMAmt.ClientID %>');
        var TextBoxMNotes = document.getElementById('<%=TextBoxMNotes.ClientID %>');


        TextBoxMAmt.value = dsn2000m.value * 2000 + dsn1000m.value * 1000 + dsn500m.value * 500 + dsn100m.value * 100 + dsn50m.value * 50 + dsn20m.value * 20 + dsn10m.value * 10 + dsn5m.value * 5 + dsn2m.value * 2 + dsn1m.value * 1

        TextBoxMNotes.value = dsn2000m.value * 1 + dsn1000m.value * 1 + dsn500m.value * 1 + dsn100m.value * 1 + dsn50m.value * 1 + dsn20m.value * 1 + dsn10m.value * 1 + dsn5m.value * 1 + dsn2m.value * 1 + dsn1m.value * 1

        var dsn2000c = document.getElementById('<%=Text2000C.ClientID %>');
        var dsn1000c = document.getElementById('<%=Text1000C.ClientID %>');
        var dsn500c = document.getElementById('<%=Text500C.ClientID %>');
        var dsn100c = document.getElementById('<%=Text100C.ClientID %>');
        var dsn50c = document.getElementById('<%=Text50C.ClientID %>');
        var dsn20c = document.getElementById('<%=Text20C.ClientID %>');
        var dsn10c = document.getElementById('<%=Text10C.ClientID %>');
        var dsn5c = document.getElementById('<%=Text5C.ClientID %>');
        var dsn2c = document.getElementById('<%=Text2C.ClientID %>');
        var dsn1c = document.getElementById('<%=Text1C.ClientID %>');

        var TextBoxAmtF = document.getElementById('<%=TextBoxAmtF.ClientID %>');
        var TextBoxNotesF = document.getElementById('<%=TextBoxNotesF.ClientID %>');


        TextBoxAmtF.value = dsn2000c.value * 2000 + dsn1000c.value * 1000 + dsn500c.value * 500 + dsn100c.value * 100 + dsn50c.value * 50 + dsn20c.value * 20 + dsn10c.value * 10 + dsn5c.value * 5 + dsn2c.value * 2 + dsn1c.value * 1
        TextBoxNotesF.value = dsn2000c.value * 1 + dsn1000c.value * 1 + dsn500c.value * 1 + dsn100c.value * 1 + dsn50c.value * 1 + dsn20c.value * 1 + dsn10c.value * 1 + dsn5c.value * 1 + dsn2c.value * 1 + dsn1c.value * 1


        var dsn2000s = document.getElementById('<%=Text2000s.ClientID %>');
        var dsn1000s = document.getElementById('<%=Text1000s.ClientID %>');
        var dsn500s = document.getElementById('<%=Text500s.ClientID %>');
        var dsn100s = document.getElementById('<%=Text100s.ClientID %>');
        var dsn50s = document.getElementById('<%=Text50s.ClientID %>');
        var dsn20s = document.getElementById('<%=Text20s.ClientID %>');
        var dsn10s = document.getElementById('<%=Text10s.ClientID %>');
        var dsn5s = document.getElementById('<%=Text5s.ClientID %>');
        var dsn2s = document.getElementById('<%=Text2s.ClientID %>');
        var dsn1s = document.getElementById('<%=Text1s.ClientID %>');


        var TextBoxAmts = document.getElementById('<%=TextBoxAmts.ClientID %>');
        var TextBoxNotes = document.getElementById('<%=TextBoxNotes.ClientID %>');


        TextBoxAmts.value = dsn2000s.value * 2000 + dsn1000s.value * 1000 + dsn500s.value * 500 + dsn100s.value * 100 + dsn50s.value * 50 + dsn20s.value * 20 + dsn10s.value * 10 + dsn5s.value * 5 + dsn2s.value * 2 + dsn1s.value * 1
        TextBoxNotes.value = dsn2000s.value * 1 + dsn1000s.value * 1 + dsn500s.value * 1 + dsn100s.value * 1 + dsn50s.value * 1 + dsn20s.value * 1 + dsn10s.value * 1 + dsn5s.value * 1 + dsn2s.value * 1 + dsn1s.value * 1





        var dsn2000e = document.getElementById('<%=Text2000e.ClientID %>');
        var dsn1000e = document.getElementById('<%=Text1000e.ClientID %>');
        var dsn500e = document.getElementById('<%=Text500e.ClientID %>');
        var dsn100e = document.getElementById('<%=Text100e.ClientID %>');
        var dsn50e = document.getElementById('<%=Text50e.ClientID %>');
        var dsn20e = document.getElementById('<%=Text20e.ClientID %>');
        var dsn10e = document.getElementById('<%=Text10e.ClientID %>');
        var dsn5e = document.getElementById('<%=Text5e.ClientID %>');
        var dsn2e = document.getElementById('<%=Text2e.ClientID %>');
        var dsn1e = document.getElementById('<%=Text1e.ClientID %>');


        var TextBoxAmtExcess = document.getElementById('<%=TextBoxNotee.ClientID %>');
        var TextBoxNotee = document.getElementById('<%=TextBoxAmtExcess.ClientID %>');


        TextBoxNotee.value = dsn2000e.value * 2000 + dsn1000e.value * 1000 + dsn500e.value * 500 + dsn100e.value * 100 + dsn50e.value * 50 + dsn20e.value * 20 + dsn10e.value * 10 + dsn5e.value * 5 + dsn2e.value * 2 + dsn1e.value * 1
        TextBoxAmtExcess.value = dsn2000e.value * 1 + dsn1000e.value * 1 + dsn500e.value * 1 + dsn100e.value * 1 + dsn50e.value * 1 + dsn20e.value * 1 + dsn10e.value * 1 + dsn5e.value * 1 + dsn2e.value * 1 + dsn1e.value * 1

        var txtdsnote = document.getElementById('<%=txtdsnote.ClientID %>');
        var txtdsnoteamt = document.getElementById('<%=txtdsnoteamt.ClientID %>');

        txtdsnote.value = TextBoxMNotes.value * 1 + TextBoxNotesF.value * 1 + TextBoxNotes.value * 1 - TextBoxAmtExcess.value * 1

        txtdsnoteamt.value = parseInt(TextBoxMAmt.value) + parseInt(TextBoxAmtF.value) + parseInt(TextBoxAmts.value) - parseInt(TextBoxNotee.value)


    }
  
    function CHECKCC() {
        var isTrue = true;
        $(function () {
            if ($('#<%= ddltoClientCode.ClientID %>').val() > 0) {
                var jj = 0;

                for (var i = 0; $('[id$=GridMoveCC] tr').length > i; i = i + 1) {

                    if ($("[id$=GridMoveCC] tbody  tr:eq(" + i + ") input[id*='CheckRowMove']:checkbox").is(':checked')) {
                        jj = 1;
                        isTrue = true;
                        break;
                    }
                    else {

                        // return false;
                    }
                }
                if (jj == 0) {
                    alert("Please select record.");
                    isTrue = false;
                }
            }
            else {
                alert("Please select Client Code");
                isTrue = false;
            }
            return isTrue;
        });
    }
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

       
//        function CheckAlphaNumeric() {
//            $(function () {
//                $('#<%=txtDepSlipNo_PickupNB.ClientID %>').keypress(function (e) {
//                    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

//                        return false;
//                    }
//                });
//            });
//        }
        $(function () {
            $('#<%=txtScratchCardNo_Pickup.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });
        $(function () {
            $('#<%=Challan_SRno_PickupNB.ClientID %>').keypress(function (e) {
                var regex = new RegExp("^[a-zA-Z0-9]+$");
                var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
                if (regex.test(str)) {
                    return true;
                }

                e.preventDefault();
                return false;

                //                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                //                    return false;
                //                }
            });
        });
        $(function () {
            $('#<%=txtUniqueCode_pickupNB.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

                    return false;
                }
            });
        });


        // Digit Validation
        //            $(function () {
        //                $('.AllowNumber').keypress(function (e) {
        //                    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
        //                        //   $('#errmsg2').html("Digits Only").show().fadeOut("slow");
        //                        return false;
        //                    }

        //                });
        //            });

        // txtThousandRupee will work on Change
        $(function () {

            $('#<%=txtThousandRupee.ClientID %>').change(function () {

                if ($('#<%=txtThousandRupee.ClientID %>').val() != "") {

                    $('#<%= lblThousandRupee.ClientID%>').val($('#<%=txtThousandRupee.ClientID %>').val() * 1000);
                    $('#<%=txtThousandRupee_P.ClientID %>').val($('#<%=txtThousandRupee.ClientID %>').val());
                    $('#<%= diffThousandRupee.ClientID %>').val($('#<%=txtThousandRupee_P.ClientID %>').val() - $('#<%=txtThousandRupee.ClientID %>').val());
                }
                else {
                    $('#<%=txtThousandRupee.ClientID %>').val(0);
                    $('#<%= lblThousandRupee.ClientID%>').val($('#<%=txtThousandRupee.ClientID %>').val() * 1000);
                    $('#<%=txtThousandRupee_P.ClientID %>').val($('#<%=txtThousandRupee.ClientID %>').val());
                    $('#<%= diffThousandRupee.ClientID %>').val($('#<%=txtThousandRupee_P.ClientID %>').val() - $('#<%=txtThousandRupee.ClientID %>').val());

                }
                TotalPiece();
                TotalPiecePhysical();
                TotalNoteAmt();
                TotalNoteAmt_Physical();

            });
        });



        //txtFiveHundredRupee
        $(function () {
            $('#<%=txtFiveHundredRupee.ClientID %>').change(function () {

                if ($('#<%=txtFiveHundredRupee.ClientID %>').val() != "") {
                    $('#<%= lblFiveHundredRupee.ClientID %>').val($('#<%=txtFiveHundredRupee.ClientID %>').val() * 500);
                    $('#<%=txtFiveHundredRupee_P.ClientID %>').val($('#<%=txtFiveHundredRupee.ClientID %>').val());
                    $('#<%= diffFiveHundredRupee.ClientID %>').val($('#<%=txtFiveHundredRupee_P.ClientID %>').val() - $('#<%=txtFiveHundredRupee.ClientID %>').val());
                }
                else {
                    $('#<%=txtFiveHundredRupee.ClientID %>').val(0);
                    $('#<%= lblFiveHundredRupee.ClientID %>').val($('#<%=txtFiveHundredRupee.ClientID %>').val() * 500);
                    $('#<%=txtFiveHundredRupee_P.ClientID %>').val($('#<%=txtFiveHundredRupee.ClientID %>').val());
                    $('#<%= diffFiveHundredRupee.ClientID %>').val($('#<%=txtFiveHundredRupee_P.ClientID %>').val() - $('#<%=txtFiveHundredRupee.ClientID %>').val());
                }
                TotalPiece();
                TotalPiecePhysical()
                TotalNoteAmt();
                TotalNoteAmt_Physical();

            });
        });
        //txtHundredRupee


        $(function () {
            $('#<%=txtHundredRupee.ClientID %>').change(function () {

                if ($('#<%=txtHundredRupee.ClientID %>').val() != "") {
                    $('#<%= lblHundredRupee.ClientID %>').val($('#<%=txtHundredRupee.ClientID %>').val() * 100);
                    $('#<%=txtHundredRupee_P.ClientID %>').val($('#<%=txtHundredRupee.ClientID %>').val());
                    $('#<%= diffHundredRupee.ClientID %>').val($('#<%=txtHundredRupee_P.ClientID %>').val() - $('#<%=txtHundredRupee.ClientID %>').val());
                }
                else {
                    $('#<%=txtHundredRupee.ClientID %>').val(0);
                    $('#<%= lblHundredRupee.ClientID %>').val($('#<%=txtHundredRupee.ClientID %>').val() * 100);
                    $('#<%=txtHundredRupee_P.ClientID %>').val($('#<%=txtHundredRupee.ClientID %>').val());
                    $('#<%= diffHundredRupee.ClientID %>').val($('#<%=txtHundredRupee_P.ClientID %>').val() - $('#<%=txtHundredRupee.ClientID %>').val());

                }
                TotalPiece();
                TotalPiecePhysical()
                TotalNoteAmt();
                TotalNoteAmt_Physical();

            });
        });
        //txtFiftyRupee


        $(function () {
            $('#<%=txtFiftyRupee.ClientID %>').change(function () {

                if ($('#<%=txtFiftyRupee.ClientID %>').val() != "") {
                    $('#<%= lblFiftyRupee.ClientID %>').val($('#<%=txtFiftyRupee.ClientID %>').val() * 50);
                    $('#<%=txtFiftyRupee_P.ClientID %>').val($('#<%=txtFiftyRupee.ClientID %>').val());
                    $('#<%= diffFiftyRupee.ClientID %>').val($('#<%=txtFiftyRupee_P.ClientID %>').val() - $('#<%=txtFiftyRupee.ClientID %>').val());
                }
                else {
                    $('#<%=txtFiftyRupee.ClientID %>').val(0);
                    $('#<%= lblFiftyRupee.ClientID %>').val($('#<%=txtFiftyRupee.ClientID %>').val() * 50);
                    $('#<%=txtFiftyRupee_P.ClientID %>').val($('#<%=txtFiftyRupee.ClientID %>').val());
                    $('#<%= diffFiftyRupee.ClientID %>').val($('#<%=txtFiftyRupee_P.ClientID %>').val() - $('#<%=txtFiftyRupee.ClientID %>').val());

                }
                TotalPiece();
                TotalPiecePhysical()
                TotalNoteAmt();
                TotalNoteAmt_Physical();

            });
        });

        // txtTwentyRupee


        $(function () {
            $('#<%=txtTwentyRupee.ClientID %>').change(function () {

                if ($('#<%=txtTwentyRupee.ClientID %>').val() != "") {

                    $('#<%= lblTwentyRupee.ClientID %>').val($('#<%=txtTwentyRupee.ClientID %>').val() * 20);
                    $('#<%=txtTwentyRupee_P.ClientID %>').val($('#<%=txtTwentyRupee.ClientID %>').val());
                    $('#<%= diffTwentyRupee.ClientID %>').val($('#<%=txtTwentyRupee_P.ClientID %>').val() - $('#<%=txtTwentyRupee.ClientID %>').val());
                }
                else {
                    $('#<%=txtTwentyRupee.ClientID %>').val(0);
                    $('#<%= lblTwentyRupee.ClientID %>').val($('#<%=txtTwentyRupee.ClientID %>').val() * 20);
                    $('#<%=txtTwentyRupee_P.ClientID %>').val($('#<%=txtTwentyRupee.ClientID %>').val());
                    $('#<%= diffTwentyRupee.ClientID %>').val($('#<%=txtTwentyRupee_P.ClientID %>').val() - $('#<%=txtTwentyRupee.ClientID %>').val());
                }
                TotalPiece();
                TotalPiecePhysical()
                TotalNoteAmt();
                TotalNoteAmt_Physical();

            });
        });
        //txtTenRupee


        $(function () {
            $('#<%=txtTenRupee.ClientID %>').change(function () {

                if ($('#<%=txtTenRupee.ClientID %>').val() != "") {
                    $('#<%= lblTenRupee.ClientID %>').val($('#<%=txtTenRupee.ClientID %>').val() * 10);
                    $('#<%=txtTenRupee_P.ClientID %>').val($('#<%=txtTenRupee.ClientID %>').val());
                    $('#<%= diffTenRupee.ClientID %>').val($('#<%=txtTenRupee_P.ClientID %>').val() - $('#<%=txtTenRupee.ClientID %>').val());
                }
                else {
                    $('#<%=txtTenRupee.ClientID %>').val(0);
                    $('#<%= lblTenRupee.ClientID %>').val($('#<%=txtTenRupee.ClientID %>').val() * 10);
                    $('#<%=txtTenRupee_P.ClientID %>').val($('#<%=txtTenRupee.ClientID %>').val());
                    $('#<%= diffTenRupee.ClientID %>').val($('#<%=txtTenRupee_P.ClientID %>').val() - $('#<%=txtTenRupee.ClientID %>').val());
                }
                TotalPiece();
                TotalPiecePhysical()
                TotalNoteAmt();
                TotalNoteAmt_Physical();

            });
        });
        // txtFiveRupee


        $(function () {
            $('#<%=txtFiveRupee.ClientID %>').change(function () {

                if ($('#<%=txtFiveRupee.ClientID %>').val() != "") {
                    $('#<%= lblFiveRupee.ClientID %>').val($('#<%=txtFiveRupee.ClientID %>').val() * 5);
                    $('#<%=txtFiveRupee_P.ClientID %>').val($('#<%=txtFiveRupee.ClientID %>').val());
                    $('#<%= diffFiveRupee.ClientID %>').val($('#<%=txtFiveRupee_P.ClientID %>').val() - $('#<%=txtFiveRupee.ClientID %>').val());
                }
                else {
                    $('#<%=txtFiveRupee.ClientID %>').val(0);
                    $('#<%= lblFiveRupee.ClientID %>').val($('#<%=txtFiveRupee.ClientID %>').val() * 5);
                    $('#<%=txtFiveRupee_P.ClientID %>').val($('#<%=txtFiveRupee.ClientID %>').val());
                    $('#<%= diffFiveRupee.ClientID %>').val($('#<%=txtFiveRupee_P.ClientID %>').val() - $('#<%=txtFiveRupee.ClientID %>').val());

                }
                TotalPiece();
                TotalPiecePhysical()
                TotalNoteAmt();
                TotalNoteAmt_Physical();

            });
        });
        // txtTwoRupee


        $(function () {
            $('#<%=txtTwoRupee.ClientID %>').change(function () {

                if ($('#<%=txtTwoRupee.ClientID %>').val() != "") {
                    $('#<%= lblTwoRupee.ClientID %>').val($('#<%=txtTwoRupee.ClientID %>').val() * 2);
                    $('#<%=txtTwoRupee_P.ClientID %>').val($('#<%=txtTwoRupee.ClientID %>').val());
                    $('#<%= diffTwoRupee.ClientID %>').val($('#<%=txtTwoRupee_P.ClientID %>').val() - $('#<%=txtTwoRupee.ClientID %>').val());
                }
                else {
                    $('#<%=txtTwoRupee.ClientID %>').val(0);
                    $('#<%= lblTwoRupee.ClientID %>').val($('#<%=txtTwoRupee.ClientID %>').val() * 2);
                    $('#<%=txtTwoRupee_P.ClientID %>').val($('#<%=txtTwoRupee.ClientID %>').val());
                    $('#<%= diffTwoRupee.ClientID %>').val($('#<%=txtTwoRupee_P.ClientID %>').val() - $('#<%=txtTwoRupee.ClientID %>').val());
                }
                TotalPiece();
                TotalPiecePhysical()
                TotalNoteAmt();
                TotalNoteAmt_Physical();

            });
        });
        // txtOneRupee

        $(function () {
            $('#<%=txtOneRupee.ClientID %>').change(function () {

                if ($('#<%=txtOneRupee.ClientID %>').val() != "") {
                    $('#<%= lblOneRupee.ClientID %>').val($('#<%=txtOneRupee.ClientID %>').val() * 1);
                    $('#<%=txtOneRupee_P.ClientID %>').val($('#<%=txtOneRupee.ClientID %>').val());
                    $('#<%= diffOneRupee.ClientID %>').val($('#<%=txtOneRupee_P.ClientID %>').val() - $('#<%=txtOneRupee.ClientID %>').val());
                }
                else {
                    $('#<%=txtOneRupee.ClientID %>').val(0);
                    $('#<%= lblOneRupee.ClientID %>').val($('#<%=txtOneRupee.ClientID %>').val() * 1);
                    $('#<%=txtOneRupee_P.ClientID %>').val($('#<%=txtOneRupee.ClientID %>').val());
                    $('#<%= diffOneRupee.ClientID %>').val($('#<%=txtOneRupee_P.ClientID %>').val() - $('#<%=txtOneRupee.ClientID %>').val());

                }
                TotalPiece();
                TotalPiecePhysical()
                TotalNoteAmt();
                TotalNoteAmt_Physical();

            });
        });
        // txtThousandRupee_P


        $(function () {
            $('#<%=txtThousandRupee_P.ClientID %>').change(function () {

                if ($('#<%=txtThousandRupee_P.ClientID %>').val() != "") {
                    $('#<%= diffThousandRupee.ClientID %>').val($('#<%=txtThousandRupee_P.ClientID %>').val() - $('#<%=txtThousandRupee.ClientID %>').val());
                }

                TotalPiecePhysical();
                TotalNoteAmt_Physical();
            });
        });
        // txtFiveHundredRupee_P


        $(function () {
            $('#<%=txtFiveHundredRupee_P.ClientID %>').change(function () {

                if ($('#<%=txtFiveHundredRupee_P.ClientID %>').val() != "") {
                    $('#<%= diffFiveHundredRupee.ClientID %>').val($('#<%=txtFiveHundredRupee_P.ClientID %>').val() - $('#<%=txtFiveHundredRupee.ClientID %>').val());
                }
                TotalPiecePhysical();
                TotalNoteAmt_Physical();
            });
        });

        //txtHundredRupee_P


        $(function () {
            $('#<%=txtHundredRupee_P.ClientID %>').change(function () {

                if ($('#<%=txtHundredRupee_P.ClientID %>').val() != "") {
                    $('#<%= diffHundredRupee.ClientID %>').val($('#<%=txtHundredRupee_P.ClientID %>').val() - $('#<%=txtHundredRupee.ClientID %>').val());
                }
                TotalPiecePhysical();
                TotalNoteAmt_Physical();
            });
        });
        // txtFiftyRupee_P


        $(function () {
            $('#<%=txtFiftyRupee_P.ClientID %>').change(function () {

                if ($('#<%=txtFiftyRupee_P.ClientID %>').val() != "") {
                    $('#<%= diffFiftyRupee.ClientID %>').val($('#<%=txtFiftyRupee_P.ClientID %>').val() - $('#<%=txtFiftyRupee.ClientID %>').val());
                }

                TotalPiecePhysical();
                TotalNoteAmt_Physical();
            });
        });
        //txtTwentyRupee_P


        $(function () {
            $('#<%=txtTwentyRupee_P.ClientID %>').change(function () {

                if ($('#<%=txtTwentyRupee_P.ClientID %>').val() != "") {
                    $('#<%= diffTwentyRupee.ClientID %>').val($('#<%=txtTwentyRupee_P.ClientID %>').val() - $('#<%=txtTwentyRupee.ClientID %>').val());
                }
                TotalPiecePhysical();
                TotalNoteAmt_Physical();
            });
        });
        //txtTenRupee_P


        $(function () {
            $('#<%=txtTenRupee_P.ClientID %>').change(function () {

                if ($('#<%=txtTenRupee_P.ClientID %>').val() != "") {
                    $('#<%= diffTenRupee.ClientID %>').val($('#<%=txtTenRupee_P.ClientID %>').val() - $('#<%=txtTenRupee.ClientID %>').val());
                }
                // TotalPiece();

                TotalPiecePhysical();
                TotalNoteAmt_Physical();
            });
        });
        // txtFiveRupee_P



        $(function () {
            $('#<%=txtFiveRupee_P.ClientID %>').change(function () {

                if ($('#<%=txtFiveRupee_P.ClientID %>').val() != "") {
                    $('#<%= diffFiveRupee.ClientID %>').val($('#<%=txtFiveRupee_P.ClientID %>').val() - $('#<%=txtFiveRupee.ClientID %>').val());
                }
                TotalPiecePhysical();
                TotalNoteAmt_Physical();
            });
        });
        //txtTwoRupee_P



        $(function () {
            $('#<%=txtTwoRupee_P.ClientID %>').change(function () {

                if ($('#<%=txtTwoRupee_P.ClientID %>').val() != "") {
                    $('#<%= diffTwoRupee.ClientID %>').val($('#<%=txtTwoRupee_P.ClientID %>').val() - $('#<%=txtTwoRupee.ClientID %>').val());
                }

                TotalPiecePhysical();
                TotalNoteAmt_Physical();
            });
        });
        //txtOneRupee_P


        $(function () {
            $('#<%=txtOneRupee_P.ClientID %>').change(function () {

                if ($('#<%=txtOneRupee_P.ClientID %>').val() != "") {
                    $('#<%= diffOneRupee.ClientID %>').val($('#<%=txtOneRupee_P.ClientID %>').val() - $('#<%=txtOneRupee.ClientID %>').val());
                }

                TotalPiecePhysical();
                TotalNoteAmt_Physical();
            });
        });

        function TotalPiece() {
            //var TotalPiece =

            var txt1000 = 0, txt500 = 0, txt100 = 0, txt50 = 0, txt20 = 0, txt10 = 0, txt5 = 0, txt2 = 0, txt1 = 0;
            if ($('#<%=txtThousandRupee.ClientID %>').val() != "") {
                txt1000 = $('#<%=txtThousandRupee.ClientID %>').val();
            }
            if ($('#<%=txtFiveHundredRupee.ClientID %>').val() != "") {
                txt500 = $('#<%=txtFiveHundredRupee.ClientID %>').val();
            }
            if ($('#<%=txtHundredRupee.ClientID %>').val() != "") {
                txt100 = $('#<%=txtHundredRupee.ClientID %>').val();
            }
            if ($('#<%=txtFiftyRupee.ClientID %>').val() != "") {
                txt50 = $('#<%=txtFiftyRupee.ClientID %>').val();
            }
            if ($('#<%=txtTwentyRupee.ClientID %>').val() != "") {
                txt20 = $('#<%=txtTwentyRupee.ClientID %>').val();
            }
            if ($('#<%=txtTenRupee.ClientID %>').val() != "") {
                txt10 = $('#<%=txtTenRupee.ClientID %>').val();
            }
            if ($('#<%=txtFiveRupee.ClientID %>').val() != "") {
                txt5 = $('#<%=txtFiveRupee.ClientID %>').val();
            }
            if ($('#<%=txtTwoRupee.ClientID %>').val() != "") {
                txt2 = $('#<%=txtTwoRupee.ClientID %>').val();
            }
            if ($('#<%=txtOneRupee.ClientID %>').val() != "") {
                txt1 = $('#<%=txtOneRupee.ClientID %>').val()

            }

            var TotalPieces = parseInt(txt1000) + parseInt(txt500) + parseInt(txt100) + parseInt(txt50) + parseInt(txt20) + parseInt(txt10) + parseInt(txt5) + parseInt(txt2) + parseInt(txt1);
            $('#<%= txtTotalNotes.ClientID %>').val(TotalPieces);
            $('#<%= txtTotalNotes_P.ClientID %>').val(TotalPieces);


            $('#<%= lblTotalNotes.ClientID %>').val(TotalPieces);

        }



        function TotalNoteAmt() {
            var lbl1000 = 0, lbl500 = 0, lbl100 = 0, lbl50 = 0, lbl20 = 0, lbl10 = 0, lbl5 = 0, lbl2 = 0, lbl1 = 0;
            if ($('#<%=lblThousandRupee.ClientID %>').val() != "") {
                lbl1000 = $('#<%=lblThousandRupee.ClientID %>').val();
            }
            if ($('#<%=lblFiveHundredRupee.ClientID %>').val() != "") {
                lbl500 = $('#<%=lblFiveHundredRupee.ClientID %>').val();
            }
            if ($('#<%=lblHundredRupee.ClientID %>').val() != "") {
                lbl100 = $('#<%=lblHundredRupee.ClientID %>').val();
            }
            if ($('#<%=lblFiftyRupee.ClientID %>').val() != "") {
                lbl50 = $('#<%=lblFiftyRupee.ClientID %>').val();
            }
            if ($('#<%= lblTwentyRupee.ClientID %>').val() != "") {
                lbl20 = $('#<%=lblTwentyRupee.ClientID %>').val();
            }
            if ($('#<%=lblTenRupee.ClientID %>').val() != "") {
                lbl10 = $('#<%=lblTenRupee.ClientID %>').val();
            }
            if ($('#<%=lblFiveRupee.ClientID %>').val() != "") {
                lbl5 = $('#<%=lblFiveRupee.ClientID %>').val();
            }
            if ($('#<%=lblTwoRupee.ClientID %>').val() != "") {
                lbl2 = $('#<%=lblTwoRupee.ClientID %>').val();
            }
            if ($('#<%=lblOneRupee.ClientID %>').val() != "") {
                lbl1 = $('#<%=lblOneRupee.ClientID %>').val();
            }
            var TotalNoteamt1 = parseInt(lbl1000) + parseInt(lbl500) + parseInt(lbl100) + parseInt(lbl50) + parseInt(lbl20) + parseInt(lbl10) + parseInt(lbl5) + parseInt(lbl2) + parseInt(lbl1);
            $('#<%= txtTotalNoteAmt.ClientID %>').val(TotalNoteamt1);
            $('#<%= txtTotalNoteAmt_P.ClientID %>').val(TotalNoteamt1);
            if ($('#<%= txtTotalCoinAmt.ClientID %>').val() == "") {
                $('#<%= txtTotalCoinAmt.ClientID %>').val(0);
            }
            $('#<%=DepositTotalAmount.ClientID %>').val(parseFloat($('#<%= txtTotalNoteAmt.ClientID %>').val()) + parseFloat($('#<%= txtTotalCoinAmt.ClientID %>').val()))
            // alert($('#<%=DepositTotalAmount.ClientID %>').text());
        }
        function TotalNoteAmt_Physical() {
            var txt1000_P = 0, txt500_P = 0, txt100_P = 0, txt50_P = 0, txt20_P = 0, txt10_P = 0, txt5_P = 0, txt2_P = 0, txt1_P = 0;

            if ($('#<%=txtThousandRupee_P.ClientID %>').val() != "") {
                txt1000_P = $('#<%=txtThousandRupee_P.ClientID %>').val() * 1000;
            }
            if ($('#<%=txtFiveHundredRupee_P.ClientID %>').val() != "") {
                txt500_P = $('#<%=txtFiveHundredRupee_P.ClientID %>').val() * 500;
            }
            if ($('#<%=txtHundredRupee_P.ClientID %>').val() != "") {
                txt100_P = $('#<%=txtHundredRupee_P.ClientID %>').val() * 100;
            }
            if ($('#<%=txtFiftyRupee_P.ClientID %>').val() != "") {
                txt50_P = $('#<%=txtFiftyRupee_P.ClientID %>').val() * 50;
            }
            if ($('#<%= txtTwentyRupee_P.ClientID %>').val() != "") {
                txt20_P = $('#<%=txtTwentyRupee_P.ClientID %>').val() * 20;
            }
            if ($('#<%=txtTenRupee_P.ClientID %>').val() != "") {
                txt10_P = $('#<%=txtTenRupee_P.ClientID %>').val() * 10;
            }
            if ($('#<%=txtFiveRupee_P.ClientID %>').val() != "") {
                txt5_P = $('#<%=txtFiveRupee_P.ClientID %>').val() * 5;
            }
            if ($('#<%=txtTwoRupee_P.ClientID %>').val() != "") {
                txt2_P = $('#<%=txtTwoRupee_P.ClientID %>').val() * 2;
            }
            if ($('#<%=txtOneRupee_P.ClientID %>').val() != "") {
                txt1_P = $('#<%=txtOneRupee_P.ClientID %>').val() * 1;
            }
            if ($('#<%= txtTotalCoinAmt_P.ClientID %>').val() == "") {
                $('#<%= txtTotalCoinAmt_P.ClientID %>').val("0");
            }
            //  alert($('#<%= txtTotalCoinAmt_P.ClientID %>').val());
            var TotalNoteAmt_P1 = parseInt(txt1000_P) + parseInt(txt500_P) + parseInt(txt100_P) + parseInt(txt50_P) + parseInt(txt20_P) + parseInt(txt10_P) + parseInt(txt5_P) + parseInt(txt2_P) + parseInt(txt1_P);
            $('#<%= txtTotalNoteAmt_P.ClientID %>').val(TotalNoteAmt_P1);
            $('#<%= TotalAmountDifference.ClientID %>').val($('#<%= txtTotalNoteAmt_P.ClientID %>').val() - $('#<%= txtTotalNoteAmt.ClientID %>').val());


            $('#<%= PhysicalTotalAmount.ClientID %>').val(parseFloat($('#<% =txtTotalNoteAmt_P.ClientID %>').val()) + parseFloat($('#<%= txtTotalCoinAmt_P.ClientID %>').val()));
            $('#<%= lblShortage.ClientID %>').val(parseFloat($('#<%= PhysicalTotalAmount.ClientID %>').val()) - parseFloat($('#<% =DepositTotalAmount.ClientID %>').val()));
            // alert($('#<%= lblShortage.ClientID %>').val());
        }
        function TotalPiecePhysical() {
            var txt1000_P = 0, txt500_P = 0, txt100_P = 0, txt50_P = 0, txt20_P = 0, txt10_P = 0, txt5_P = 0, txt2_P = 0, txt1_P = 0;

            if ($('#<%=txtThousandRupee_P.ClientID %>').val() != "") {
                txt1000_P = $('#<%=txtThousandRupee_P.ClientID %>').val();
            }
            if ($('#<%=txtFiveHundredRupee_P.ClientID %>').val() != "") {
                txt500_P = $('#<%=txtFiveHundredRupee_P.ClientID %>').val();
            }
            if ($('#<%=txtHundredRupee_P.ClientID %>').val() != "") {
                txt100_P = $('#<%=txtHundredRupee_P.ClientID %>').val();
            }
            if ($('#<%=txtFiftyRupee_P.ClientID %>').val() != "") {
                txt50_P = $('#<%=txtFiftyRupee_P.ClientID %>').val();
            }
            if ($('#<%= txtTwentyRupee_P.ClientID %>').val() != "") {
                txt20_P = $('#<%=txtTwentyRupee_P.ClientID %>').val();
            }
            if ($('#<%=txtTenRupee_P.ClientID %>').val() != "") {
                txt10_P = $('#<%=txtTenRupee_P.ClientID %>').val();
            }
            if ($('#<%=txtFiveRupee_P.ClientID %>').val() != "") {
                txt5_P = $('#<%=txtFiveRupee_P.ClientID %>').val();
            }
            if ($('#<%=txtTwoRupee_P.ClientID %>').val() != "") {
                txt2_P = $('#<%=txtTwoRupee_P.ClientID %>').val();
            }
            if ($('#<%=txtOneRupee_P.ClientID %>').val() != "") {
                txt1_P = $('#<%=txtOneRupee_P.ClientID %>').val();
            }

            var TotalPieces_P = parseInt(txt1000_P) + parseInt(txt500_P) + parseInt(txt100_P) + parseInt(txt50_P) + parseInt(txt20_P) + parseInt(txt10_P) + parseInt(txt5_P) + parseInt(txt2_P) + parseInt(txt1_P);
            $('#<%= txtTotalNotes_P.ClientID %>').val(TotalPieces_P);

            $('#<%= TotalNotesPieces_Diff.ClientID%>').val($('#<%= txtTotalNotes_P.ClientID %>').val() - $('#<%= txtTotalNotes.ClientID %>').val());

        }
        ///  Coin Calculation

        // txt10Coin


        $(function () {
            $('#<%=txt10Coin.ClientID %>').change(function () {

                if ($('#<%=txt10Coin.ClientID %>').val() != "") {

                    $('#<%= lbl10Coin.ClientID%>').val($('#<%=txt10Coin.ClientID %>').val() * 10);
                    $('#<%=txt10Coin_P.ClientID %>').val($('#<%=txt10Coin.ClientID %>').val());
                    $('#<%= diff10Coin.ClientID %>').val($('#<%=txt10Coin_P.ClientID %>').val() - $('#<%=txt10Coin.ClientID %>').val());

                }
                else {
                    $('#<%=txt10Coin.ClientID %>').val(0);
                    $('#<%= lbl10Coin.ClientID%>').val($('#<%=txt10Coin.ClientID %>').val() * 10);
                    $('#<%=txt10Coin_P.ClientID %>').val($('#<%=txt10Coin.ClientID %>').val());
                    $('#<%= diff10Coin.ClientID %>').val($('#<%=txt10Coin_P.ClientID %>').val() - $('#<%=txt10Coin.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical()
                TotalCoinAmt();


            });
        });
        // txt5Coin



        $(function () {
            $('#<%=txt5Coin.ClientID %>').change(function () {

                if ($('#<%=txt5Coin.ClientID %>').val() != "") {

                    $('#<%= lbl5Coin.ClientID%>').val($('#<%=txt5Coin.ClientID %>').val() * 5);
                    $('#<%=txt5Coin_P.ClientID %>').val($('#<%=txt5Coin.ClientID %>').val());
                    $('#<%= diff5Coin.ClientID %>').val($('#<%=txt5Coin_P.ClientID %>').val() - $('#<%=txt5Coin.ClientID %>').val());

                }
                else {
                    $('#<%=txt5Coin.ClientID %>').val(0);
                    $('#<%= lbl5Coin.ClientID%>').val($('#<%=txt5Coin.ClientID %>').val() * 5);
                    $('#<%=txt5Coin_P.ClientID %>').val($('#<%=txt5Coin.ClientID %>').val());
                    $('#<%= diff5Coin.ClientID %>').val($('#<%=txt5Coin_P.ClientID %>').val() - $('#<%=txt5Coin.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical()
                TotalCoinAmt();


            });
        });

        // txt2Coin


        $(function () {
            $('#<%=txt2Coin.ClientID %>').change(function () {

                if ($('#<%=txt2Coin.ClientID %>').val() != "") {

                    $('#<%= lbl2Coin.ClientID%>').val($('#<%=txt2Coin.ClientID %>').val() * 2);
                    $('#<%=txt2Coin_P.ClientID %>').val($('#<%=txt2Coin.ClientID %>').val());
                    $('#<%= diff2Coin.ClientID %>').val($('#<%=txt2Coin_P.ClientID %>').val() - $('#<%=txt2Coin.ClientID %>').val());

                }
                else {
                    $('#<%=txt2Coin.ClientID %>').val(0);
                    $('#<%= lbl2Coin.ClientID%>').val($('#<%=txt2Coin.ClientID %>').val() * 2);
                    $('#<%=txt2Coin_P.ClientID %>').val($('#<%=txt2Coin.ClientID %>').val());
                    $('#<%= diff2Coin.ClientID %>').val($('#<%=txt2Coin_P.ClientID %>').val() - $('#<%=txt2Coin.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical()
                TotalCoinAmt();


            });
        });

        // txt1Coin


        $(function () {
            $('#<%=txt1Coin.ClientID %>').change(function () {

                if ($('#<%=txt1Coin.ClientID %>').val() != "") {

                    $('#<%= lbl1Coin.ClientID%>').val($('#<%=txt1Coin.ClientID %>').val() * 1);
                    $('#<%=txt1Coin_P.ClientID %>').val($('#<%=txt1Coin.ClientID %>').val());
                    $('#<%= diff1coin.ClientID %>').val($('#<%=txt1Coin_P.ClientID %>').val() - $('#<%=txt1Coin.ClientID %>').val());

                }
                else {
                    $('#<%=txt1Coin.ClientID %>').val(0);
                    $('#<%= lbl1Coin.ClientID%>').val($('#<%=txt1Coin.ClientID %>').val() * 1);
                    $('#<%=txt1Coin_P.ClientID %>').val($('#<%=txt1Coin.ClientID %>').val());
                    $('#<%= diff1coin.ClientID %>').val($('#<%=txt1Coin_P.ClientID %>').val() - $('#<%=txt1Coin.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical();
                TotalCoinAmt();


            });
        });

        // txt50paisa


        $(function () {
            $('#<%=txt50paisa.ClientID %>').change(function () {

                if ($('#<%=txt50paisa.ClientID %>').val() != "") {

                    $('#<%= lbl50paisa.ClientID%>').val($('#<%=txt50paisa.ClientID %>').val() * 0.5);
                    $('#<%=txt50paisa_P.ClientID %>').val($('#<%=txt50paisa.ClientID %>').val());
                    $('#<%= diff50paisa.ClientID %>').val($('#<%=txt50paisa_P.ClientID %>').val() - $('#<%=txt50paisa.ClientID %>').val());

                }
                else {
                    $('#<%=txt50paisa.ClientID %>').val(0);
                    $('#<%= lbl50paisa.ClientID%>').val($('#<%=txt50paisa.ClientID %>').val() * 0.5);
                    $('#<%=txt50paisa_P.ClientID %>').val($('#<%=txt50paisa.ClientID %>').val());
                    $('#<%= diff50paisa.ClientID %>').val($('#<%=txt50paisa_P.ClientID %>').val() - $('#<%=txt50paisa.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical()
                TotalCoinAmt();


            });
        });
        // txt25paisa

        $(function () {
            $('#<%=txt25paisa.ClientID %>').change(function () {

                if ($('#<%=txt25paisa.ClientID %>').val() != "") {

                    $('#<%= lbl25paisa.ClientID%>').val($('#<%=txt25paisa.ClientID %>').val() * 0.25);
                    $('#<%=txt25paisa_P.ClientID %>').val($('#<%=txt25paisa.ClientID %>').val());
                    $('#<%= diff25paisa.ClientID %>').val($('#<%=txt25paisa_P.ClientID %>').val() - $('#<%=txt25paisa.ClientID %>').val());

                }
                else {
                    $('#<%=txt25paisa.ClientID %>').val(0);
                    $('#<%= lbl25paisa.ClientID%>').val($('#<%=txt25paisa.ClientID %>').val() * 0.25);
                    $('#<%=txt25paisa_P.ClientID %>').val($('#<%=txt25paisa.ClientID %>').val());
                    $('#<%= diff25paisa.ClientID %>').val($('#<%=txt25paisa_P.ClientID %>').val() - $('#<%=txt25paisa.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical()
                TotalCoinAmt();


            });
        });
        // txt20paisa

        $(function () {
            $('#<%=txt20paisa.ClientID %>').change(function () {

                if ($('#<%=txt20paisa.ClientID %>').val() != "") {

                    $('#<%= lbl20paisa.ClientID%>').val($('#<%=txt20paisa.ClientID %>').val() * 0.20);
                    $('#<%=txt20paisa_P.ClientID %>').val($('#<%=txt20paisa.ClientID %>').val());
                    $('#<%= diff20paisa.ClientID %>').val($('#<%=txt20paisa_P.ClientID %>').val() - $('#<%=txt20paisa.ClientID %>').val());

                }
                else {
                    $('#<%=txt20paisa.ClientID %>').val(0);
                    $('#<%= lbl20paisa.ClientID%>').val($('#<%=txt20paisa.ClientID %>').val() * 0.20);
                    $('#<%=txt20paisa_P.ClientID %>').val($('#<%=txt20paisa.ClientID %>').val());
                    $('#<%= diff20paisa.ClientID %>').val($('#<%=txt20paisa_P.ClientID %>').val() - $('#<%=txt20paisa.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical()
                TotalCoinAmt();


            });
        });
        // txt10paisa


        $(function () {
            $('#<%=txt10paisa.ClientID %>').change(function () {

                if ($('#<%=txt10paisa.ClientID %>').val() != "") {

                    $('#<%= lbl10paisa.ClientID%>').val($('#<%=txt10paisa.ClientID %>').val() * 0.10);
                    $('#<%=txt10paisa_P.ClientID %>').val($('#<%=txt10paisa.ClientID %>').val());
                    $('#<%= diff10paisa.ClientID %>').val($('#<%=txt10paisa_P.ClientID %>').val() - $('#<%=txt10paisa.ClientID %>').val());

                }
                else {
                    $('#<%=txt10paisa.ClientID %>').val(0);
                    $('#<%= lbl10paisa.ClientID%>').val($('#<%=txt10paisa.ClientID %>').val() * 0.10);
                    $('#<%=txt10paisa_P.ClientID %>').val($('#<%=txt10paisa.ClientID %>').val());
                    $('#<%= diff10paisa.ClientID %>').val($('#<%=txt10paisa_P.ClientID %>').val() - $('#<%=txt10paisa.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical()
                TotalCoinAmt();


            });
        });
        // txt5paisa


        $(function () {
            $('#<%=txt5paisa.ClientID %>').change(function () {

                if ($('#<%=txt5paisa.ClientID %>').val() != "") {

                    $('#<%= lbl5paisa.ClientID%>').val($('#<%=txt5paisa.ClientID %>').val() * 0.05);
                    $('#<%=txt5paisa_P.ClientID %>').val($('#<%=txt5paisa.ClientID %>').val());
                    $('#<%= diff5paisa.ClientID %>').val($('#<%=txt5paisa_P.ClientID %>').val() - $('#<%=txt5paisa.ClientID %>').val());

                }
                else {
                    $('#<%=txt5paisa.ClientID %>').val(0);
                    $('#<%= lbl5paisa.ClientID%>').val($('#<%=txt5paisa.ClientID %>').val() * 0.05);
                    $('#<%=txt5paisa_P.ClientID %>').val($('#<%=txt5paisa.ClientID %>').val());
                    $('#<%= diff5paisa.ClientID %>').val($('#<%=txt5paisa_P.ClientID %>').val() - $('#<%=txt5paisa.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical()
                TotalCoinAmt();


            });
        });
        // txt1Paisa


        $(function () {
            $('#<%=txt1Paisa.ClientID %>').change(function () {

                if ($('#<%=txt1Paisa.ClientID %>').val() != "") {

                    $('#<%= lbl1Paisa.ClientID%>').val($('#<%=txt1Paisa.ClientID %>').val() * 0.01);
                    $('#<%=txt1Paisa_P.ClientID %>').val($('#<%=txt1Paisa.ClientID %>').val());
                    $('#<%= diff1Paisa.ClientID %>').val($('#<%=txt1Paisa_P.ClientID %>').val() - $('#<%=txt1Paisa.ClientID %>').val());

                }
                else {
                    $('#<%=txt1Paisa.ClientID %>').val(0);
                    $('#<%= lbl1Paisa.ClientID%>').val($('#<%=txt1Paisa.ClientID %>').val() * 0.01);
                    $('#<%=txt1Paisa_P.ClientID %>').val($('#<%=txt1Paisa.ClientID %>').val());
                    $('#<%= diff1Paisa.ClientID %>').val($('#<%=txt1Paisa_P.ClientID %>').val() - $('#<%=txt1Paisa.ClientID %>').val());

                }
                TotalCoinsPieces();
                TotalCoinPiecePhysical()
                TotalCoinAmt();


            });
        });
        // txt10Coin_P


        $(function () {
            $('#<%=txt10Coin_P.ClientID %>').change(function () {
                if ($('#<%=txt10Coin_P.ClientID %>').val() != "") {
                    $('#<%= diff10Coin.ClientID %>').val($('#<%=txt10Coin_P.ClientID %>').val() - $('#<%=txt10Coin.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });
        // txt5Coin_P


        $(function () {
            $('#<%=txt5Coin_P.ClientID %>').change(function () {
                if ($('#<%=txt5Coin_P.ClientID %>').val() != "") {
                    $('#<%= diff5Coin.ClientID %>').val($('#<%=txt5Coin_P.ClientID %>').val() - $('#<%=txt5Coin.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });
        // txt2Coin_P



        $(function () {
            $('#<%=txt2Coin_P.ClientID %>').change(function () {
                if ($('#<%=txt2Coin_P.ClientID %>').val() != "") {
                    $('#<%= diff2Coin.ClientID  %>').val($('#<%= txt2Coin_P.ClientID %>').val() - $('#<%= txt2Coin.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });
        //txt1Coin_P


        $(function () {
            $('#<%=txt1Coin_P.ClientID %>').change(function () {
                if ($('#<%=txt1Coin_P.ClientID %>').val() != "") {
                    $('#<%= diff1coin.ClientID  %>').val($('#<%= txt1Coin_P.ClientID %>').val() - $('#<%= txt1Coin.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });
        // txt50paisa_P


        $(function () {
            $('#<%=txt50paisa_P.ClientID %>').change(function () {
                if ($('#<%=txt50paisa_P.ClientID %>').val() != "") {
                    $('#<%= diff50paisa.ClientID  %>').val($('#<%= txt50paisa_P.ClientID %>').val() - $('#<%= txt50paisa.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });

        // txt25paisa_P


        $(function () {
            $('#<%=txt25paisa_P.ClientID %>').change(function () {
                if ($('#<%=txt25paisa_P.ClientID %>').val() != "") {
                    $('#<%= diff25paisa.ClientID  %>').val($('#<%= txt25paisa_P.ClientID %>').val() - $('#<%=txt25paisa.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });
        // txt20paisa_P

        $(function () {
            $('#<%=txt20paisa_P.ClientID %>').change(function () {
                if ($('#<%=txt20paisa_P.ClientID %>').val() != "") {
                    $('#<%=diff20paisa.ClientID %>').val($('#<%= txt20paisa_P.ClientID %>').val() - $('#<%= txt20paisa.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });
        // txt10paisa_P


        $(function () {
            $('#<%=txt10paisa_P.ClientID %>').change(function () {
                if ($('#<%=txt10paisa_P.ClientID %>').val() != "") {
                    $('#<%= diff10paisa.ClientID  %>').val($('#<%= txt10paisa_P.ClientID %>').val() - $('#<%=txt10paisa.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });
        // txt5paisa_P


        $(function () {
            $('#<%=txt5paisa_P.ClientID %>').change(function () {
                if ($('#<%=txt5paisa_P.ClientID %>').val() != "") {
                    $('#<%= diff5paisa.ClientID  %>').val($('#<%= txt5paisa_P.ClientID %>').val() - $('#<%= txt5paisa.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });
        // txt1Paisa_P


        $(function () {
            $('#<%=txt1Paisa_P.ClientID %>').change(function () {
                if ($('#<%=txt1Paisa_P.ClientID %>').val() != "") {
                    $('#<%= diff1Paisa.ClientID  %>').val($('#<%= txt1Paisa_P.ClientID %>').val() - $('#<%= txt1Paisa.ClientID %>').val());
                }
                TotalCoinPiecePhysical();
                TotalCoinAmt_Physical();
            });
        });

        function TotalCoinAmt_Physical() {
            var coin10_P = 0, coin5_P = 0, coin2_P = 0, coin1_P = 0, paisa50_P = 0, paisa25_P = 0, paisa20_P = 0, paisa10_P = 0, paisa5_P = 0, paisa1_P = 0;
            if ($('#<%=txt10Coin_P.ClientID %>').val() != "") {
                coin10_P = $('#<%=txt10Coin_P.ClientID %>').val() * 10;
            }
            if ($('#<%=txt5Coin_P.ClientID %>').val() != "") {
                coin5_P = $('#<%=txt5Coin_P.ClientID %>').val() * 5;
            }
            if ($('#<%=txt2Coin_P.ClientID %>').val() != "") {
                coin2_P = $('#<%=txt2Coin_P.ClientID %>').val() * 2;
            }
            if ($('#<%=txt1Coin_P.ClientID %>').val() != "") {
                coin1_P = $('#<%=txt1Coin_P.ClientID %>').val() * 1;
            }
            if ($('#<%=txt50paisa_P.ClientID %>').val() != "") {
                paisa50_P = $('#<%=txt50paisa_P.ClientID %>').val() * 0.50;
            }
            if ($('#<%=txt25paisa_P.ClientID %>').val() != "") {
                paisa25_P = $('#<%=txt25paisa_P.ClientID %>').val() * 0.25;
            }
            if ($('#<%=txt20paisa_P.ClientID %>').val() != "") {
                paisa20_P = $('#<%=txt20paisa_P.ClientID %>').val() * 0.20;
            }
            if ($('#<%=txt10paisa_P.ClientID %>').val() != "") {
                paisa10_P = $('#<%=txt10paisa_P.ClientID %>').val() * 0.10;
            }
            if ($('#<%=txt5paisa_P.ClientID %>').val() != "") {
                paisa5_P = $('#<%=txt5paisa_P.ClientID %>').val() * 0.05;

            }
            if ($('#<%=txt1Paisa_P.ClientID %>').val() != "") {
                paisa1_P = $('#<%=txt1Paisa_P.ClientID %>').val() * 0.01;

            }
            var TotalCoinsAmt_P = parseFloat(coin10_P) + parseFloat(coin5_P) + parseFloat(coin2_P) + parseFloat(coin1_P) + parseFloat(paisa50_P) + parseFloat(paisa25_P) + parseFloat(paisa20_P) + parseFloat(paisa10_P) + parseFloat(paisa5_P) + parseFloat(paisa1_P);

            $('#<%= txtTotalCoinAmt_P.ClientID %>').val(TotalCoinsAmt_P);
            $('#<%= PhysicalTotalAmount.ClientID %>').val(parseFloat($('#<% =txtTotalNoteAmt_P.ClientID %>').val()) + parseFloat($('#<%= txtTotalCoinAmt_P.ClientID %>').val()));

            $('#<%= lblShortage.ClientID %>').val(parseFloat($('#<%= PhysicalTotalAmount.ClientID %>').val()) - parseFloat($('#<% =DepositTotalAmount.ClientID %>').val()));

        }

        $(function () {
            $('.CoinCalculate').keyup(function () {

                CoinsPhysicalCalculation();
                CoinsCalculation();
            });
        });
        function TotalCoinPiecePhysical() {
            var coin10_P = 0, coin5_P = 0, coin2_P = 0, coin1_P = 0, paisa50_P = 0, paisa25_P = 0, paisa20_P = 0, paisa10_P = 0, paisa5_P = 0, paisa1_P = 0;
            if ($('#<%=txt10Coin_P.ClientID %>').val() != "") {
                coin10_P = $('#<%=txt10Coin_P.ClientID %>').val();
            }
            if ($('#<%=txt5Coin_P.ClientID %>').val() != "") {
                coin5_P = $('#<%=txt5Coin_P.ClientID %>').val();
            }
            if ($('#<%=txt2Coin_P.ClientID %>').val() != "") {
                coin2_P = $('#<%=txt2Coin_P.ClientID %>').val();
            }
            if ($('#<%=txt1Coin_P.ClientID %>').val() != "") {
                coin1_P = $('#<%=txt1Coin_P.ClientID %>').val();
            }
            if ($('#<%=txt50paisa_P.ClientID %>').val() != "") {
                paisa50_P = $('#<%=txt50paisa_P.ClientID %>').val();
            }
            if ($('#<%=txt25paisa_P.ClientID %>').val() != "") {
                paisa25_P = $('#<%=txt25paisa_P.ClientID %>').val();
            }
            if ($('#<%=txt20paisa_P.ClientID %>').val() != "") {
                paisa20_P = $('#<%=txt20paisa_P.ClientID %>').val();
            }
            if ($('#<%=txt10paisa_P.ClientID %>').val() != "") {
                paisa10_P = $('#<%=txt10paisa_P.ClientID %>').val();
            }
            if ($('#<%=txt5paisa_P.ClientID %>').val() != "") {
                paisa5_P = $('#<%=txt5paisa_P.ClientID %>').val()

            }
            if ($('#<%=txt1Paisa_P.ClientID %>').val() != "") {
                paisa1_P = $('#<%=txt1Paisa_P.ClientID %>').val()

            }
            var TotalCoinsPieces_P = parseInt(coin10_P) + parseInt(coin5_P) + parseInt(coin2_P) + parseInt(coin1_P) + parseInt(paisa50_P) + parseInt(paisa25_P) + parseInt(paisa20_P) + parseInt(paisa10_P) + parseInt(paisa5_P) + parseInt(paisa1_P);

            $('#<%= txtTotalCoins_P.ClientID %>').val(TotalCoinsPieces_P);

            $('#<%= TotalCoinsPieces_Diff.ClientID %>').val(parseFloat($('#<%= txtTotalCoins_P.ClientID %>').val()) - parseFloat($('#<%= txtTotalCoins.ClientID %>').val()));
        }
        function TotalCoinsPieces() {
            //var TotalPiece =
            var coin10 = 0, coin5 = 0, coin2 = 0, coin1 = 0, paisa50 = 0, paisa25 = 0, paisa20 = 0, paisa10 = 0, paisa5 = 0, paisa1 = 0;
            if ($('#<%=txt10Coin.ClientID %>').val() != "") {
                coin10 = $('#<%=txt10Coin.ClientID %>').val();
            }
            if ($('#<%=txt5Coin.ClientID %>').val() != "") {
                coin5 = $('#<%=txt5Coin.ClientID %>').val();
            }
            if ($('#<%=txt2Coin.ClientID %>').val() != "") {
                coin2 = $('#<%=txt2Coin.ClientID %>').val();
            }
            if ($('#<%=txt1Coin.ClientID %>').val() != "") {
                coin1 = $('#<%=txt1Coin.ClientID %>').val();
            }
            if ($('#<%=txt50paisa.ClientID %>').val() != "") {
                paisa50 = $('#<%=txt50paisa.ClientID %>').val();
            }
            if ($('#<%=txt25paisa.ClientID %>').val() != "") {
                paisa25 = $('#<%=txt25paisa.ClientID %>').val();
            }
            if ($('#<%=txt20paisa.ClientID %>').val() != "") {
                paisa20 = $('#<%=txt20paisa.ClientID %>').val();
            }
            if ($('#<%=txt10paisa.ClientID %>').val() != "") {
                paisa10 = $('#<%=txt10paisa.ClientID %>').val();
            }
            if ($('#<%=txt5paisa.ClientID %>').val() != "") {
                paisa5 = $('#<%=txt5paisa.ClientID %>').val()

            }
            if ($('#<%=txt1Paisa.ClientID %>').val() != "") {
                paisa1 = $('#<%=txt1Paisa.ClientID %>').val()

            }
            var TotalCoinsPieces = parseInt(coin10) + parseInt(coin5) + parseInt(coin2) + parseInt(coin1) + parseInt(paisa50) + parseInt(paisa25) + parseInt(paisa20) + parseInt(paisa10) + parseInt(paisa5) + parseInt(paisa1);
            $('#<%= txtTotalCoins.ClientID %>').val(TotalCoinsPieces);

            // $('#<%= txtTotalCoins_P.ClientID %>').val(TotalCoinsPieces);
            $('#<%= lblTotalCoins.ClientID %>').val(TotalCoinsPieces);
        }
        function TotalCoinAmt() {

            var Coin10 = 0, Coin5 = 0, Coin2 = 0, Coin1 = 0, paisa50 = 0, paisa25 = 0, paisa20 = 0, paisa10 = 0, paisa5 = 0, paisa1 = 0;
            if ($('#<%=lbl10Coin.ClientID %>').val() != "") {
                Coin10 = $('#<%=lbl10Coin.ClientID %>').val();
            }
            if ($('#<%=lbl5Coin.ClientID %>').val() != "") {
                Coin5 = $('#<%=lbl5Coin.ClientID %>').val();
            }
            if ($('#<%=lbl2Coin.ClientID %>').val() != "") {
                Coin2 = $('#<%=lbl2Coin.ClientID %>').val();
            }
            if ($('#<%=lbl1Coin.ClientID %>').val() != "") {
                Coin1 = $('#<%=lbl1Coin.ClientID %>').val();
            }
            if ($('#<%= lbl50paisa.ClientID %>').val() != "") {
                paisa50 = $('#<%=lbl50paisa.ClientID %>').val();
            }
            if ($('#<%=lbl25paisa.ClientID %>').val() != "") {
                paisa25 = $('#<%=lbl25paisa.ClientID %>').val();
            }
            if ($('#<%=lbl20paisa.ClientID %>').val() != "") {
                paisa20 = $('#<%=lbl20paisa.ClientID %>').val();
            }
            if ($('#<%=lbl10paisa.ClientID %>').val() != "") {
                paisa10 = $('#<%=lbl10paisa.ClientID %>').val();
            }
            if ($('#<%=lbl5paisa.ClientID %>').val() != "") {
                paisa5 = $('#<%=lbl5paisa.ClientID %>').val();
            }
            if ($('#<%=lbl1Paisa.ClientID %>').val() != "") {
                paisa1 = $('#<%=lbl1Paisa.ClientID %>').val();
            }
            var TotalCoinamt1 = parseFloat(Coin10) + parseFloat(Coin5) + parseFloat(Coin2) + parseFloat(Coin1) + parseFloat(paisa50) + parseFloat(paisa25) + parseFloat(paisa20) + parseFloat(paisa10) + parseFloat(paisa5) + parseFloat(paisa1);
            $('#<%= txtTotalCoinAmt.ClientID %>').val(TotalCoinamt1);
            $('#<%= txtTotalCoinAmt_P.ClientID %>').val(TotalCoinamt1);
            if ($('#<%= txtTotalNoteAmt.ClientID %>').val() == "") {
                $('#<%= txtTotalNoteAmt.ClientID %>').val(0);
            }
            $('#<%=DepositTotalAmount.ClientID %>').val(parseFloat($('#<%= txtTotalNoteAmt.ClientID %>').val()) + parseFloat($('#<%= txtTotalCoinAmt.ClientID %>').val()))
            //alert($('#<%=DepositTotalAmount.ClientID %>').text());
            $('#<%= PhysicalTotalAmount.ClientID %>').val(parseFloat($('#<% =txtTotalNoteAmt_P.ClientID %>').val()) + parseFloat($('#<%= txtTotalCoinAmt_P.ClientID %>').val()));

            $('#<%= lblShortage.ClientID %>').val(parseFloat($('#<%= PhysicalTotalAmount.ClientID %>').val()) - parseFloat($('#<% =DepositTotalAmount.ClientID %>').val()));

        }
        function CoinsPhysicalCalculation() {
            $(function () {
                //var txtThousandRupee = 0, txtFiveHundredRupee = 0, txtThousandRupee_P = 0;
                if ($('#<%=txt10Coin.ClientID %>').val() != "") {

                    $('#<%=txt10Coin_P.ClientID %>').val($('#<%=txt10Coin.ClientID %>').val());

                }
                if ($('#<%=txt5Coin.ClientID %>').val() != "") {
                    $('#<%=txt5Coin_P.ClientID %>').val($('#<%=txt5Coin.ClientID %>').val());

                }
                if ($('#<%=txt2Coin.ClientID %>').val() != "") {
                    $('#<%=txt2Coin_P.ClientID %>').val($('#<%=txt2Coin.ClientID %>').val());

                }
                if ($('#<%=txt1Coin.ClientID %>').val() != "") {
                    $('#<%=txt1Coin_P.ClientID %>').val($('#<%=txt1Coin.ClientID %>').val());

                }
                if ($('#<%=txt50paisa.ClientID %>').val() != "") {
                    $('#<%=txt50paisa_P.ClientID %>').val($('#<%=txt50paisa.ClientID %>').val());

                }
                if ($('#<%=txt25paisa.ClientID %>').val() != "") {
                    $('#<%=txt25paisa_P.ClientID %>').val($('#<%=txt25paisa.ClientID %>').val());

                }
                if ($('#<%=txt20paisa.ClientID %>').val() != "") {
                    $('#<%=txt20paisa_P.ClientID %>').val($('#<%=txt20paisa.ClientID %>').val());

                }
                if ($('#<%=txt10paisa.ClientID %>').val() != "") {
                    $('#<%=txt10paisa_P.ClientID %>').val($('#<%=txt10paisa.ClientID %>').val());

                }
                if ($('#<%=txt5paisa.ClientID %>').val() != "") {
                    $('#<%=txt5paisa_P.ClientID %>').val($('#<%=txt5paisa.ClientID %>').val());

                }
                if ($('#<%=txt1Paisa.ClientID %>').val() != "") {
                    $('#<%=txt1Paisa_P.ClientID %>').val($('#<%=txt1Paisa.ClientID %>').val());

                }

            });
        }
        function CoinsCalculation() {
            $('#<%= lbl10Coin.ClientID%>').val($('#<%=txt10Coin.ClientID %>').val() * 10);
            $('#<%= lbl5Coin.ClientID %>').val($('#<%=txt5Coin.ClientID %>').val() * 5);
            $('#<%= lbl2Coin.ClientID  %>').val($('#<%= txt2Coin.ClientID %>').val() * 2);
            $('#<%= lbl1Coin.ClientID  %>').val($('#<%= txt1Coin.ClientID %>').val() * 1);
            $('#<%= lbl50paisa.ClientID  %>').val($('#<%= txt50paisa.ClientID %>').val() * .50);
            $('#<%= lbl25paisa.ClientID  %>').val($('#<%= txt25paisa.ClientID %>').val() * .25);
            $('#<%= lbl20paisa.ClientID  %>').val($('#<%= txt20paisa.ClientID %>').val() * .20);
            $('#<%= lbl10paisa.ClientID  %>').val($('#<%= txt10paisa.ClientID %>').val() * .10);
            $('#<%= lbl5paisa.ClientID  %>').val($('#<%= txt5paisa.ClientID %>').val() * .05);
            $('#<%= lbl1Paisa.ClientID  %>').val($('#<%= txt1Paisa.ClientID %>').val() * .01);

        }

    }
</script>
<style type="text/css">
    .ModalPopupBG
    {
        background-color: rgb(253, 253, 253);
        filter: alpha(opacity=90);
        opacity: 0.8;
    }
    .Popupindent
    {
        background-color: #ddd;
        margin: 0px auto;
        width: 200px;
        position: relative;
        border: Gray 2px inset;
    }
    .TdClass1
    {
        font-weight: bold;
        border-bottom: 1px;
        border-top: 1px;
        border-bottom-color: Black;
        border-top-style: solid;
        border-bottom-color: Black;
        border-bottom-style: solid;
    }
    
    
    .style1
    {
        height: 27px;
    }
    
    
    .BorderBottom
    {
        border-bottom: 2px;
        border-bottom-color: Gray;
        border-bottom-style: solid;
    }
    
    .modal2
    {
        position: fixed;
        z-index: 999;
        height: 100%;
        width: 100%;
        top: 0;
        background-color: gray;
        filter: alpha(opacity=60);
        opacity: 0.9;
        -moz-opacity: 0.8;
    }
    
    .center2
    {
        z-index: 1000;
        margin: 300px auto;
        padding: 10px;
        width: 100px;
        height: 110px;
        background-color: White ;
        border-radius: 10px;
        filter: alpha(opacity=100);
        opacity: 1;
        -moz-opacity: 1;
    }
</style>
<table width="100%" cellspacing="0" border="0">
    <%--  <tr align="left" style="background: #E3F9F9">
     <td>
      <div class="modal">
             <div class="center">
         <table>
          <tr>
          <td>
              <asp:Button ID="Button1" runat="server" Text="Button" /></td>
          <td>
              <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox></td>
          </tr>
         </table>
         </div> 
        </div>
     </td>
     </tr>--%>
    <tr align="left" style="background: #E3F9F9">
        <td align="left" width="18%" valign="bottom">
            Dep-Slip no:<font color="red">*</font>
        </td>
        <td align="left" width="18%" valign="bottom">
            Scratch Card No :<font color="red">*</font>
        </td>
        <td align="left" width="18%" valign="bottom">
            Challan/SR No:
        </td>
        <td align="left" width="18%" valign="bottom">
            Unique Code :
        </td>
        <td align="left" width="28%" valign="bottom">
            Remarks<font color="red">*</font>
        </td>
    </tr>
    <tr align="left" style="background: #E3F9F9; height: 20px">
        <td align="left" width="18%" valign="top">
            <%-- class="BorderBottom"--%>
            <asp:TextBox ID="txtDepSlipNo_PickupNB"  TabIndex="24"
                runat="server"></asp:TextBox>
        </td>
        <td align="left" width="18%" valign="top">
            <%-- class="BorderBottom"--%>
            <asp:TextBox ID="txtScratchCardNo_Pickup" TabIndex="25" MaxLength="8" class="AllowNumber"
                runat="server"></asp:TextBox>
        </td>
        <td align="left" width="18%" valign="top">
            <%-- class="BorderBottom"--%>
            <asp:TextBox ID="Challan_SRno_PickupNB" TabIndex="26" runat="server"></asp:TextBox>
        </td>
        <td align="left" width="18%" valign="top">
            <%-- class="BorderBottom"--%>
            <asp:TextBox ID="txtUniqueCode_pickupNB" TabIndex="27" runat="server"></asp:TextBox>
        </td>
        <td align="left" width="28%" valign="top">
            <%-- class="BorderBottom"--%>
            <asp:TextBox TextMode="MultiLine" ID="txtRemarks_PickupNB" TabIndex="28" runat="server"
                Width="232px"></asp:TextBox>
        </td>
  </tr> 
   <tr align="left" id ="BankAccDetails" visible="false" runat="server" style="background: #E3F9F9; height: 20px">
        <td align="left" width="18%" valign="top">
            <asp:Label ID="Label34" runat="server" Text="Bank Account No :" ></asp:Label><font color="red">*</font>
        </td>
        <td align="left"  width="18%" valign="top">
            <asp:DropDownList ID="ddlBankAccno" AutoPostBack="true"  Height="22px" Width="155px" 
                runat="server" onselectedindexchanged="ddlBankAccno_SelectedIndexChanged">
            </asp:DropDownList>
        </td>
        <td align="left" width="18%" valign="top">
              <asp:Label ID="Label41" runat="server" Text="Deposit Bank Branch:"></asp:Label><font color="red">*</font>
        </td>
        <td colspan="2" align="left" width="18%" valign="top">
         <asp:DropDownList ID="ddlDepositbankbranch" Height="22px" Width="155px" runat="server">
            </asp:DropDownList>
        </td>
       
  </tr> 
    <tr align="left" style="background: #E3F9F9; height: 20px">
        <td align="left" width="18%" valign="top" colspan="1" class="BorderBottom">
            <asp:RadioButtonList ID="RDB_ByDenom_ByAmt" RepeatDirection="Horizontal" runat="server"
                AutoPostBack="true" OnSelectedIndexChanged="RDB_ByDenom_ByAmt_SelectedIndexChanged">
                <asp:ListItem Text="ByDeno" Selected="True" Value="0"></asp:ListItem>
                <asp:ListItem Text="ByAmt" Value="1"></asp:ListItem>
            </asp:RadioButtonList>
        </td>
        <td align="left" width="18%" valign="top" colspan="4" class="BorderBottom">
            <asp:Button ID="btnByAmt" runat="server" Visible="false" Text="Save" Width="62px"
                OnClick="btnByAmt_Click" />
        </td>
    </tr>
    <tr align="left" id="trSealNo" runat="server" style="background: #E3F9F9; height: 20px">
        <td align="left" width="18%" valign="top" colspan="5">
            <font style="font-weight: bold">Your are adding New seal No </font>
        </td>
    </tr>
    <tr align="left" id="trSealNoData" runat="server" style="background: #E3F9F9; height: 20px">
        <td align="left" width="18%" valign="top" colspan="4">
            <%--  <asp:UpdatePanel ID="UpdatePanel63" runat="server">
           <ContentTemplate >--%>
            Seal No:&nbsp;
            <asp:TextBox ID="txtSealno_PickupNB" TabIndex="29" MaxLength="8" class="AllowNumber"
                runat="server"></asp:TextBox>
            &nbsp;&nbsp; Currency :&nbsp;&nbsp;
            <asp:DropDownList ID="ddlCurrency" runat="server" Height="22px" Width="100px">
                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                <asp:ListItem Text="Rupees" Selected="True" Value="1"></asp:ListItem>
            </asp:DropDownList>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="Label24" runat="server" Text="Client Code :"></asp:Label> 
            <asp:Label ID="ddlClientCode" runat="server"  Width="164px" Text=""></asp:Label>
            <%-- </ContentTemplate>
           
             </asp:UpdatePanel>--%>
        </td>
        <td> <asp:Button ID="btnMove" runat="server" Visible="false"  Text="Change ClientCode" ToolTip=" Change your Client Code if you need" onclick="btnMove_Click" /></td>
    </tr>
    <tr align="left" style="background: #E3F9F9;">
        <td colspan="5">
            <%-- <Deno:DenominationUserControl ID="UserDeno" runat="server" />--%>
            <%--     <asp:UpdatePanel ID="UpdatePanel61" runat="server">
           <ContentTemplate >--%>
            <table width="100%" id="TableDenomination" runat="server" cellspacing="0" border="0">
                <tr align="left" style="background: #E3F9F9">
                    <td width="5%" class="TdClass1">
                        Notes
                    </td>
                    <td width="10%" class="TdClass1">
                        Deposit Slip
                    </td>
                    <td width="13%" class="TdClass1">
                        Depsoit Slip Amt
                    </td>
                    <td width="13%" class="TdClass1">
                        Physical Count
                    </td>
                    <td width="6%" class="TdClass1">
                        Difference
                    </td>
                    <td width="13%" align="center" class="TdClass1">
                        Coins
                    </td>
                    <td width="10%" class="TdClass1">
                        Deposit Slip
                    </td>
                    <td width="13%" class="TdClass1">
                        Deposit Slip Amt
                    </td>
                    <td width="12%" class="TdClass1">
                        Physical Count
                    </td>
                    <td width="5%" class="TdClass1">
                        Difference
                    </td>
                </tr>
                <tr align="left" style="background: #E3F9F9">
                    <td colspan="10">
                        <div style="overflow: auto; height: 360px">
                            <table width="100%" style="height: 357px">
                                <tr align="left" style="background: #E3F9F9">
                                    <td width="5%">
                                        <asp:Label ID="Label1" Width="55px" runat="server" Text="1000 Rs"></asp:Label>
                                    </td>
                                    <td width="10%">
                                        <asp:TextBox ID="txtThousandRupee" class="AllowNumber" runat="server" Width="80px"
                                            MaxLength="7" TabIndex="30"></asp:TextBox>
                                    </td>
                                    <td width="13%">
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="lblThousandRupee" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                            runat="server" Text="0"></asp:TextBox>
                                    </td>
                                    <td width="13%">
                                        <asp:TextBox ID="txtThousandRupee_P" Width="80px" class="AllowNumber" MaxLength="7"
                                            runat="server" TabIndex="41"></asp:TextBox>
                                    </td>
                                    <td width="6%" align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="diffThousandRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td width="15%">
                                        &nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label10" Width="90px" runat="server" Text="10 Rs(Coins)"></asp:Label>
                                    </td>
                                    <td width="10%">
                                        <asp:TextBox ID="txt10Coin" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="52"></asp:TextBox>
                                    </td>
                                    <td align="center" width="13%">
                                        <asp:TextBox ID="lbl10Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td width="12%">
                                        <asp:TextBox ID="txt10Coin_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="64"></asp:TextBox>
                                    </td>
                                    <td align="center" width="4%">
                                        <asp:TextBox ID="diff10Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td>
                                        &nbsp;
                                        <asp:Label ID="Label2" Width="55px" runat="server" Text="500 Rs"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiveHundredRupee" Width="80px" class="AllowNumber" MaxLength="7"
                                            runat="server" TabIndex="31"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="lblFiveHundredRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiveHundredRupee_P" Width="80px" class="AllowNumber" MaxLength="7"
                                            runat="server" TabIndex="42"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="diffFiveHundredRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label11" Width="82px" runat="server" Text="5 Rs(Coins)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt5Coin" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="53"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="lbl5Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt5Coin_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="65"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="diff5Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td>
                                        &nbsp;
                                        <asp:Label ID="Label3" Width="55px" runat="server" Text="100 Rs"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtHundredRupee" Width="80px" MaxLength="7" class="AllowNumber"
                                            runat="server" TabIndex="32"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblHundredRupee" BackColor="#E3F9F9"
                                            BorderWidth="0px" runat="server" Text="0" Width="80px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtHundredRupee_P" Width="80px" MaxLength="7" class="AllowNumber"
                                            runat="server" TabIndex="43"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="diffHundredRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label12" Width="82px" runat="server" Text="2 Rs(Coins)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt2Coin" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="54"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="lbl2Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt2Coin_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="66"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="diff2Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td>
                                        &nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label4" Width="45px" runat="server" Text="50 Rs"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiftyRupee" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="33"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblFiftyRupee" BackColor="#E3F9F9"
                                            Width="80px" BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiftyRupee_P" Width="80px" MaxLength="7" class="AllowNumber"
                                            runat="server" TabIndex="44"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="diffFiftyRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label13" Width="82px" runat="server" Text="1 Rs(Coins)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt1Coin" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="55"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="lbl1Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt1Coin_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="67"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="diff1coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td>
                                        &nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label5" Width="45px" runat="server" Text="20 Rs"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTwentyRupee" class="AllowNumber" Width="80px" MaxLength="7" runat="server"
                                            TabIndex="34"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblTwentyRupee" BackColor="#E3F9F9"
                                            Width="80px" BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTwentyRupee_P" Width="80px" class="AllowNumber" MaxLength="7"
                                            runat="server" TabIndex="45"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="diffTwentyRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label14" Width="110px" runat="server" Text="50 Paisa(Coins)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt50paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="56"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="lbl50paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt50paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="68"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="diff50paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td>
                                        &nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label6" Width="45px" runat="server" Text="10 Rs"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTenRupee" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="35"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblTenRupee" Width="80px" BackColor="#E3F9F9"
                                            BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTenRupee_P" Width="80px" class="AllowNumber" MaxLength="7" runat="server"
                                            TabIndex="46"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="diffTenRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label15" Width="110px" runat="server" Text="25 Paisa(Coins)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt25paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="57"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="lbl25paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt25paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="69"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="diff25paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label7" Width="40" runat="server" Text="5 Rs"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiveRupee" Width="80px" class="AllowNumber" MaxLength="7" runat="server"
                                            TabIndex="35"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblFiveRupee" Width="80px" BackColor="#E3F9F9"
                                            BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFiveRupee_P" Width="80px" class="AllowNumber" MaxLength="7" runat="server"
                                            TabIndex="47"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="diffFiveRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label16" Width="110px" runat="server" Text="20 Paisa(Coins)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt20paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="58"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="lbl20paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt20paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="70"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="diff20paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label8" Width="40px" runat="server" Text="2 Rs"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTwoRupee" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="37"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblTwoRupee" Width="80px" BackColor="#E3F9F9"
                                            BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTwoRupee_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="48"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="diffTwoRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label17" Width="110px" runat="server" Text="10 Paisa(Coins)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt10paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="59"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="lbl10paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt10paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="71"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="diff10paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label9" Width="40px" runat="server" Text="1 Rs"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtOneRupee" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="38"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblOneRupee" Width="80px" BackColor="#E3F9F9"
                                            BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtOneRupee_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="49"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="diffOneRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                            runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;
                                        <asp:Label ID="Label18" Width="100px" runat="server" Text="5 Paisa(Coins)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt5paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="60"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="lbl5paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt5paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="72"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="diff5paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td colspan="5">
                                    </td>
                                    <td>
                                        &nbsp;
                                        <asp:Label ID="Label19" Width="100px" runat="server" Text="1 Paisa(Coins)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt1Paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="61"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="lbl1Paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt1Paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                            TabIndex="73"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="diff1Paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                            ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td>
                                        <asp:Label ID="Label20" Width="75px" runat="server" Text="Total Notes"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTotalNotes" Width="80px" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTotalNotes_P" Width="80px" Enabled="false" runat="server" TabIndex="50"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="TotalNotesPieces_Diff" BackColor="#E3F9F9" Width="80px" Enabled="false"
                                            BorderWidth="0px" runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="Label22" Width="75" runat="server" Text="Total Coins"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTotalCoins" Width="80px" Enabled="false" runat="server" TabIndex="62"></asp:TextBox>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTotalCoins_P" Width="80px" Enabled="false" runat="server" TabIndex="74"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TotalCoinsPieces_Diff" Width="80px" BackColor="#E3F9F9" Enabled="false"
                                            BorderWidth="0px" runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td class="style1">
                                        &nbsp;
                                        <asp:Label ID="Label21" Width="70px" runat="server" Text="Total Amt"></asp:Label>
                                    </td>
                                    <td class="style1">
                                        <asp:TextBox ID="txtTotalNoteAmt" Width="80px" Enabled="false" runat="server" TabIndex="40"></asp:TextBox>
                                    </td>
                                    <td class="style1">
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTotalNoteAmt_P" Width="80px" Enabled="false" runat="server" TabIndex="51"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="TotalAmountDifference" BackColor="#E3F9F9" Width="80px" Enabled="false"
                                            BorderWidth="0px" runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                    <td class="style1">
                                        <asp:Label ID="Label23" Width="100" runat="server" Text="Total Coin Amt"></asp:Label>
                                    </td>
                                    <td class="style1">
                                        <asp:TextBox ID="txtTotalCoinAmt" Width="80px" Enabled="false" runat="server" TabIndex="63"></asp:TextBox>
                                    </td>
                                    <td class="style1">
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTotalCoinAmt_P" Width="80px" Enabled="false" runat="server" TabIndex="75"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TotalCoinsamountdifference" Width="80px" BackColor="#E3F9F9" Enabled="false"
                                            BorderWidth="0px" runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr align="left" style="background: #E3F9F9">
                                    <td colspan="10" style="font-weight: bold">
                                        Total Notes:<asp:TextBox ID="lblTotalNotes" BackColor="#E3F9F9" Width="80px" Enabled="false"
                                            BorderWidth="0px" runat="server" Text="0"></asp:TextBox>Total Coins :
                                        <asp:TextBox ID="lblTotalCoins" BackColor="#E3F9F9" Width="80px" Enabled="false"
                                            BorderWidth="0px" runat="server" Text="0"></asp:TextBox>(Dep.) Total Amount:
                                        <asp:TextBox ID="DepositTotalAmount" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                            Text="0" runat="server"></asp:TextBox>(Phy.) Total Amount:<asp:TextBox ID="PhysicalTotalAmount"
                                                runat="server" BackColor="#E3F9F9" Width="80px" BorderWidth="0px" Text="0"></asp:TextBox>
                                        (Phy.)Shortage:
                                        <asp:TextBox ID="lblShortage" runat="server" BackColor="#E3F9F9" Width="80px" ReadOnly="true"
                                            BorderWidth="0px" Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <%-- <tr align="left" style="background: #E3F9F9">
        <td colspan="10">
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnAddnewSeal" runat="server" Text="Add New Seal" Enabled="false"    Height="20px" 
                Width="106px" /> &nbsp;&nbsp; <asp:Button ID="BtnUploadImage" Height="20px" Width="106px" Enabled="false"  runat="server" Text="Upload Image" /> &nbsp;&nbsp;<asp:Button 
                ID="btnSave_NB"  Height="20px"  runat="server" Text="Save" 
                onclick="btnSave_NB_Click" />&nbsp;&nbsp; <asp:Button
                ID="btnAddDiscr" Enabled="false"   Height="20px" runat="server" Text="Add Disc." />&nbsp;&nbsp; <asp:Button ID="btnAddNewDepositSlipNo"   Height="20px" runat="server" Enabled="false"
                    Text="Add New Dep-Slip No." /> </td>
     </tr>--%>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>
            <%--</ContentTemplate>
              <Triggers>
                 <asp:AsyncPostBackTrigger ControlID="RDB_ByDenom_ByAmt" EventName="SelectedIndexChanged" />
              </Triggers>
             </asp:UpdatePanel>--%>
        </td>
    </tr>
    <tr align="left" style="background: #E3F9F9">
        <td colspan="5" style="margin-left: 40px">
           &nbsp;&nbsp;
            <asp:Button ID="btnDiscrPickups" runat="server" Visible="false" style="margin-left:10px" Height="22px" Text="Select Discr. Pickups" 
                onclick="btnDiscrPickups_Click"  />
            <asp:Button ID="btnPendingPickups" runat="server" style="margin-left:10px" Visible="false" Height="22px" Text="Select Pending Pickups"
                OnClick="btnPendingPickups_Click" />
            <asp:Button ID="btnAddnewSeal" runat="server" Text="Add New Seal" style="margin-left:10px" Enabled="false"
                Height="22px" Width="100px" OnClick="btnAddnewSeal_Click" />
           
            <asp:Button ID="BtnUploadImage" Height="22px" style="margin-left:10px" 
                Width="95px" Enabled="false" runat="server"
                Text="Upload Image" onclick="BtnUploadImage_Click" />
           
            <asp:Button ID="btnSave_NB" Height="22px" style="margin-left:10px" Width="50px" runat="server" Text="Save"
                OnClick="btnSave_NB_Click" />
            
            <asp:Button ID="BtnBurialSave" Height="22px" style="margin-left:10px" Width="80px" Visible="false" runat="server"
                Text="Save" OnClick="BtnBurialSave_Click" />
            
             <asp:Button ID="btnViewDiscr" Height="22px" style="margin-left:10px" runat="server" OnClick="btnViewDiscr_Click" Text="View Disc." />
            <asp:Button ID="btnAddDiscr" Enabled="false" style="margin-left:10px" 
                Height="22px" runat="server" Text="Add Disc." onclick="btnAddDiscr_Click" />
            <asp:Button ID="btnAddNewDepositSlipNo" Height="22px" style="margin-left:10px" runat="server" Enabled="false"
                Text="Add New Dep-Slip No." Width="145px" OnClick="btnAddNewDepositSlipNo_Click" />
            
            <asp:Button ID="btnSIgnature" Visible="false" style="margin-left:10px" Width="105px" Height="22px" runat="server"
                Text="View Signature" OnClick="btnSIgnature_Click" />
          
            <asp:Button ID="btnViewDepSlip" Width="100px" style="margin-left:10px" Height="22px" runat="server" Text="View Dep-Slip"
                OnClick="btnViewDepSlip_Click" />
        </td>
    </tr>
</table>
<asp:HiddenField ID="hdnImagevalidate" runat="server" />
<ajaxToolkit:ModalPopupExtender ID="Imagebox" runat="server" BackgroundCssClass="ModalPopupBG"
    TargetControlID="hdnImagevalidate" PopupDragHandleControlID="movable1" PopupControlID="dialog"
    CancelControlID="btnCancel">
</ajaxToolkit:ModalPopupExtender>
<asp:Panel ID="dialog" Style="display: none;" runat="server">
    <div class="Popupindent" id="movable1">
        <table cellspacing="0" cellpadding="0" border="0" class="tan-border" style="border: Solid 3px #8caee1;
            width: 200px; height: 70%">
            <tr style="background-color: #8caee1;">
                <td style="height: 10%; color: White; font-weight: bold; font-size: larger" align="left">
                    View Signature
                </td>
                <%--<td align="right"  >
                                        <asp:ImageButton ID="ImgCancelBtn"  ImageUrl="~/Images/close.gif" OnClick="ImgCancelBtn_Click" ToolTip="Close"   runat="server" />
                                    </td>--%>
            </tr>
            <tr style="background-color: #8caee1;">
                <td>
                    <asp:Image ID="Image1" runat="server" Visible="true" Height="150px" Width="150px" />
                </td>
            </tr>
            <tr style="background-color: #8caee1;">
                <td align="center">
                    <asp:Button ID="btnCancel" runat="server" Style="width: 60" Text="Cancel" OnClick="btnCancel_Click" />
                </td>
            </tr>
        </table>
    </div>
</asp:Panel>
<asp:HiddenField ID="hdnDepslipvalidate" runat="server" />
<ajaxToolkit:ModalPopupExtender ID="depslipPopup" runat="server" BackgroundCssClass="ModalPopupBG"
    TargetControlID="hdnDepslipvalidate" PopupDragHandleControlID="movable" PopupControlID="dialog1"
    RepositionMode="RepositionOnWindowResizeAndScroll">
</ajaxToolkit:ModalPopupExtender>
<asp:Panel ID="dialog1" Style="display: none; position: absolute;" runat="server">
    <div id="movable">
        <table cellspacing="0" cellpadding="0" border="0" class="tan-border" style="border: Solid 3px #8caee1;
            width: 450px; height: 70%">
            <tr style="background-color: #8caee1;">
                <td style="height: 10%; color: White; font-weight: bold; font-size: larger" align="left">
                    View Dep-Slip
                </td>
                <%--<td align="right"  >
                                        <asp:ImageButton ID="ImgCancelBtn"  ImageUrl="~/Images/close.gif" OnClick="ImgCancelBtn_Click" ToolTip="Close"   runat="server" />
                                    </td>--%>
            </tr>
            <tr style="background-color: #8caee1;">
                <td id="attach" runat="server">
                </td>
            </tr>
            <tr style="background-color: #8caee1;">
                <td align="center">
                    <asp:Button ID="btnCancel1" runat="server" Style="width: 60" Text="Cancel" OnClick="btnCancel1_Click" />
                </td>
            </tr>
        </table>
    </div>
</asp:Panel>
<asp:HiddenField ID="hdnpendingPickups" runat="server" />
<ajaxToolkit:ModalPopupExtender ID="ModalPopupPendingPickups" runat="server" BackgroundCssClass="ModalPopupBG"
    TargetControlID="hdnpendingPickups" CancelControlID="btnCancel2" PopupDragHandleControlID="movable"
    PopupControlID="PanelPendingPickups" RepositionMode="RepositionOnWindowResizeAndScroll">
</ajaxToolkit:ModalPopupExtender>
<asp:Panel ID="PanelPendingPickups" Style="display: none; position: absolute;" runat="server">
    <div id="Div1">
        <table cellspacing="0" runat="server" id="tablepickups" cellpadding="0" border="0"
            class="tan-border" style="border: Solid 3px #8caee1; width: 400px; height: 70%">
            <tr style="background-color: #8caee1;">
                <td colspan="8" style="height: 10%; color: White; font-weight: bold; font-size: larger"
                    align="left">
                    Select Pending Pickups
                </td>
            </tr>
            <tr>
                <td valign="bottom">
                    <asp:Label ID="lblBranch" runat="server" Text="Branch:"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="bottom">
                    <asp:Label ID="lblTotPhyAmount" runat="server" Text="Tot Phy Amount:"></asp:Label>
                </td>
                <td valign="bottom">
                    <asp:Label ID="lblStopName" runat="server" Text="Stop Name:"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="bottom">
                    <asp:Label ID="lblStopDesc" runat="server" Text="Stop Desc:"></asp:Label>
                </td>
                <td valign="bottom">
                    <asp:Label ID="Label27" runat="server" Text="Burial/CIT:"></asp:Label>
                </td>
                <td valign="bottom">
                    <asp:Button ID="btnOK" style="margin-left:1px; margin-top:10px;width:37px" runat="server" Text="OK" OnClick="btnOK_Click" />
                    <asp:Button ID="btnCancel2" style=" margin-top:10px; width:60px"  runat="server" Text="Cancel" OnClick="btnCancel2_Click" />
                </td>
            </tr>
            <tr>
                <td valign="top">
                 <%--   <asp:UpdatePanel ID="UpdatePanel10"   runat="server">
                        <ContentTemplate>--%>
                            <asp:TextBox ID="txtBranch" BorderWidth="0px" ReadOnly="true" Width="80%" runat="server"></asp:TextBox>
                     <%--   </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="top">
                  <%--  <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>--%>
                            <asp:TextBox ID="txtTotPhyAmount" BorderWidth="0px" ReadOnly="true" Width="80%" runat="server"></asp:TextBox>
                     <%--   </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                <td valign="top">
                  <%--  <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>--%>
                            <asp:TextBox ID="txtStopName" BorderWidth="0px" ReadOnly="true" Width="80%" runat="server"></asp:TextBox>
                     <%--   </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="top">
                    <%--<asp:UpdatePanel ID="UpdatePanel12" runat="server">
                        <ContentTemplate>--%>
                            <asp:TextBox ID="txtStopDesc" BorderWidth="0px" ReadOnly="true" Width="80%" runat="server"></asp:TextBox>
                        <%--</ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:RadioButtonList ID="rdbBurial_CIT" RepeatDirection="Horizontal" AutoPostBack="true"
                                OnSelectedIndexChanged="rdbBurial_CIT_SelectedIndexChanged" runat="server">
                                <asp:ListItem Text="Burial" Value="B"></asp:ListItem>
                                <asp:ListItem Text="CIT" Value="C"></asp:ListItem>
                            </asp:RadioButtonList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td valign="bottom">
                    <asp:Label ID="lblFromDate" runat="server" Text="From Date:"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="bottom">
                    <asp:Label ID="Label37" runat="server" Text="To Date:"></asp:Label>
                </td>
                <td valign="bottom">
                    <asp:Label ID="lblddlBranch" runat="server" Text="Branch:"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="bottom">
                    <asp:Label ID="Label39" runat="server" Text="Billing Customer:"></asp:Label>
                </td>
                <td valign="bottom">
                    <asp:Label ID="Label40" runat="server" Text="Customer:"></asp:Label>
                </td>
                <td valign="bottom">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtfromdatepopup" Width="70%" runat="server"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="txtfromdatepopup" TargetControlID="txtfromdatepopup">
                            </ajaxToolkit:CalendarExtender>
                        </ContentTemplate>
                     
                    </asp:UpdatePanel>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtTodatepopup"  Width="70%" runat="server"></asp:TextBox>
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="txtTodatepopup" TargetControlID="txtTodatepopup">
                            </ajaxToolkit:CalendarExtender>
                        </ContentTemplate>
                       
                    </asp:UpdatePanel>
                </td>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlBranch" Width="120" runat="server">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlbilltocust" Width="120" OnSelectedIndexChanged="ddlbilltocust_SelectedIndexChanged"
                                AutoPostBack="true" runat="server">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlcust" Width="120" runat="server">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlbilltocust" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="8">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="4" style="font-weight: bold; font-size: larger">
                    <asp:Label Style="margin-left: 50px" ID="LBL_BURIAL" runat="server" Text="Burial Pending Pickup:"></asp:Label>
                    <asp:Label Style="margin-left: 50px" ID="LBL_CIT" runat="server" Visible="false" Text="CIT pending Pickup:"></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td colspan="3" style="font-weight: bold; font-size: larger">
                    <asp:Label ID="Label26" runat="server" Text="Selected Pickup:">  </asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div style="width: 400px; margin-left: 50px; border: 2px solid gray; height: 200px;
                        max-height: 200px; overflow: scroll">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="GridBurial" Width="250%" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                     DataKeyNames="dailyrunstopid" AutoGenerateColumns="False" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="false" runat="server">
                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="gray" CssClass="grid-header" />
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width=".5%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width=".5%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAll" ToolTip="Select All" Text='<%# Eval("dailyrunstopid") %>'
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckRow" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Name" >
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lblCdpid" Visible="false" runat="server" Text='<%# Eval("cdpid") %>'></asp:Label>
                                                <asp:Label ID="lblCustomername" Visible="false" runat="server" Text='<%# Eval("Customername") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_1000" Visible="false" runat="server" Text='<%# Eval("note_1000") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_500" Visible="false" runat="server" Text='<%# Eval("note_500") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_100" Visible="false" runat="server" Text='<%# Eval("note_100") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_50" Visible="false" runat="server" Text='<%# Eval("note_50") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_20" Visible="false" runat="server" Text='<%# Eval("note_20") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_10" Visible="false" runat="server" Text='<%# Eval("note_10") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_5" Visible="false" runat="server" Text='<%# Eval("note_5") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_2" Visible="false" runat="server" Text='<%# Eval("note_2") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_1" Visible="false" runat="server" Text='<%# Eval("note_1") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_5" Visible="false" runat="server" Text='<%# Eval("coin_5") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_2" Visible="false" runat="server" Text='<%# Eval("coin_2") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_1" Visible="false" runat="server" Text='<%# Eval("coin_1") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_050" Visible="false" runat="server" Text='<%# Eval("coin_050") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_025" Visible="false" runat="server" Text='<%# Eval("coin_025") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_010" Visible="false" runat="server" Text='<%# Eval("coin_010") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_005" Visible="false" runat="server" Text='<%# Eval("coin_005") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_001" Visible="false" runat="server" Text='<%# Eval("coin_001") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_020" Visible="false" runat="server" Text='<%# Eval("coin_020") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_10" Visible="false" runat="server" Text='<%# Eval("coin_10") %>'></asp:Label>
                                                <asp:Label ID="lbl_isCheck" Visible="false" runat="server" Text='<%# Eval("isCheck") %>'></asp:Label>
                                                <asp:Label ID="lbl_depositcdpid" Visible="false" runat="server" Text='<%# Eval("depositcdpid") %>'></asp:Label>
                                                <asp:Label ID="lbldailyrunstopid" Visible="false" runat="server" Text='<%# Eval("dailyrunstopid") %>'></asp:Label>
                                                <asp:Label ID="lblstopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("stopname") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Run Date">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_rundate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("rundate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Dep. Slip No" HeaderStyle-Wrap="True">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_depslipno" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("depslipno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical Amt">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupamount_actual" runat="server" class="amt" CssClass="normalTextSmaller"
                                                    Text='<%# Eval("pickupamount_actual") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Deposit Pickup Amt">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupamount_depslip" runat="server" CssClass="normalTextSmaller"
                                                    Visible="true" Text='<%# Eval("pickupamount_depslip") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Route No">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Routeno" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("routeno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ServiceType">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_ServiceType" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("servicetype") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="BilltoCustomer">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_billtocust" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("billtocustomer") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Type">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_stoptypename" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("StopTypeName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                   <%--  <asp:UpdateProgress ID="UpdateProgress2" DynamicLayout="true" runat="server">
                                            <ProgressTemplate>
                                               <div class="modal">
                                                    <div class="center1">
                                                     <asp:Image ID="imgProgress2" ImageUrl="~/Images/progress2.gif" runat="server" />
                                                     </div>
                                                      </div>
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>--%>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="rdbBurial_CIT" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </td>
                <td align="center">
                    <asp:Button ID="btnRight" style="margin-left:5px;margin-right:5px;" runat="server" Text=">>" OnClick="btnRight_Click" />
                    <br />
                    <br />
                    <asp:Button ID="btnLeft" style="margin-left:5px;margin-right:5px;" runat="server" Text="<<" OnClick="btnLeft_Click" />
                </td>
                <td colspan="3">
                    <div style="width: 400px; margin-right: 50px; border: 2px solid gray; height: 200px;
                        max-height: 200px; overflow: scroll">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="GridSelected" Width="250%" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                    ShowFooter="true" DataKeyNames="dailyrunstopid" AutoGenerateColumns="False" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="false" runat="server">
                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="gray" CssClass="grid-header" />
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width=".5%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width=".5%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAllSelected" ToolTip="Select All" Text='<%# Eval("dailyrunstopid") %>'
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckRowSelected" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Name">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lblCdpid" Visible="false" runat="server" Text='<%# Eval("cdpid") %>'></asp:Label>
                                                <asp:Label ID="lblCustomername" Visible="false" runat="server" Text='<%# Eval("Customername") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_1000" Visible="false" runat="server" Text='<%# Eval("note_1000") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_500" Visible="false" runat="server" Text='<%# Eval("note_500") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_100" Visible="false" runat="server" Text='<%# Eval("note_100") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_50" Visible="false" runat="server" Text='<%# Eval("note_50") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_20" Visible="false" runat="server" Text='<%# Eval("note_20") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_10" Visible="false" runat="server" Text='<%# Eval("note_10") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_5" Visible="false" runat="server" Text='<%# Eval("note_5") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_2" Visible="false" runat="server" Text='<%# Eval("note_2") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_1" Visible="false" runat="server" Text='<%# Eval("note_1") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_10" Visible="false" runat="server" Text='<%# Eval("coin_10") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_5" Visible="false" runat="server" Text='<%# Eval("coin_5") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_2" Visible="false" runat="server" Text='<%# Eval("coin_2") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_1" Visible="false" runat="server" Text='<%# Eval("coin_1") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_050" Visible="false" runat="server" Text='<%# Eval("coin_050") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_025" Visible="false" runat="server" Text='<%# Eval("coin_025") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_020" Visible="false" runat="server" Text='<%# Eval("coin_020") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_010" Visible="false" runat="server" Text='<%# Eval("coin_010") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_005" Visible="false" runat="server" Text='<%# Eval("coin_005") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_001" Visible="false" runat="server" Text='<%# Eval("coin_001") %>'></asp:Label>
                                                <asp:Label ID="lbl_isCheck" Visible="false" runat="server" Text='<%# Eval("isCheck") %>'></asp:Label>
                                                <asp:Label ID="lbl_depositcdpid" Visible="false" runat="server" Text='<%# Eval("depositcdpid") %>'></asp:Label>
                                                <asp:Label ID="lbldailyrunstopid" Visible="false" runat="server" Text='<%# Eval("dailyrunstopid") %>'></asp:Label>
                                                <asp:Label ID="lblstopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("stopname") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Run Date" >
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_rundate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("rundate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Dep. Slip No" HeaderStyle-Wrap="True">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_depslipno" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("depslipno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical Amt">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupamount_actual" runat="server" class="amt" CssClass="normalTextSmaller"
                                                    Text='<%# Eval("pickupamount_actual") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Deposit Pickup Amt">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupamount_depslip" runat="server" CssClass="normalTextSmaller"
                                                    Visible="true" Text='<%# Eval("pickupamount_depslip") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Route No">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_routeno" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("routeno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ServiceType">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_servicetype" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("servicetype") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="BilltoCustomer">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_billtocust" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("billtocustomer") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Type">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_stoptypename" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("StopTypeName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <%--  <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click" />
                                   <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                                   <asp:AsyncPostBackTrigger ControlID ="btnPendingPickups" EventName ="Click" />
                                <asp:AsyncPostBackTrigger ControlID="rdbBurial_CIT" EventName="SelectedIndexChanged" />
                             
                            </Triggers>--%>
                        </asp:UpdatePanel>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="8">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="8" style="height: 10%; font-weight: bold; font-size: larger" align="left">
                    <asp:Label Style="margin-left: 50px" ID="Label28" runat="server" Text="Selected Pickups Burial/CIT:"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="8">
                    <div style="width: 830px; margin-left: 50px; border: 2px solid gray; height: 200px;
                        max-height: 200px; overflow: scroll">
                        <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="GrdBurialSelected" Width="250%" HeaderStyle-BackColor="#eeeeee"
                                    EnableViewState="True" ShowFooter="true" DataKeyNames="dailyrunstopid" AutoGenerateColumns="False"
                                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                                    AllowSorting="True" BorderColor="#ffffff" AllowPaging="false" OnRowDataBound="GrdBurialSelected_RowDataBound"
                                    runat="server">
                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="gray" CssClass="grid-header" />
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width=".5%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width=".5%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAllBurSelected" ToolTip="Select All" Text='<%# Eval("dailyrunstopid") %>'
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckRowBurSelected" OnCheckedChanged="CheckRowBurSelected_OnCheckedChanged"
                                                    Checked="true" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Name" >
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lblCdpid" Visible="false" runat="server" Text='<%# Eval("cdpid") %>'></asp:Label>
                                                <asp:Label ID="lblCustomername" Visible="false" runat="server" Text='<%# Eval("Customername") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_1000" Visible="false" runat="server" Text='<%# Eval("note_1000") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_500" Visible="false" runat="server" Text='<%# Eval("note_500") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_100" Visible="false" runat="server" Text='<%# Eval("note_100") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_50" Visible="false" runat="server" Text='<%# Eval("note_50") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_20" Visible="false" runat="server" Text='<%# Eval("note_20") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_10" Visible="false" runat="server" Text='<%# Eval("note_10") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_5" Visible="false" runat="server" Text='<%# Eval("note_5") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_2" Visible="false" runat="server" Text='<%# Eval("note_2") %>'></asp:Label>
                                                <asp:Label ID="lbl_note_1" Visible="false" runat="server" Text='<%# Eval("note_1") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_10" Visible="false" runat="server" Text='<%# Eval("coin_10") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_5" Visible="false" runat="server" Text='<%# Eval("coin_5") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_2" Visible="false" runat="server" Text='<%# Eval("coin_2") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_1" Visible="false" runat="server" Text='<%# Eval("coin_1") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_050" Visible="false" runat="server" Text='<%# Eval("coin_050") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_025" Visible="false" runat="server" Text='<%# Eval("coin_025") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_020" Visible="false" runat="server" Text='<%# Eval("coin_020") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_010" Visible="false" runat="server" Text='<%# Eval("coin_010") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_005" Visible="false" runat="server" Text='<%# Eval("coin_005") %>'></asp:Label>
                                                <asp:Label ID="lbl_coin_001" Visible="false" runat="server" Text='<%# Eval("coin_001") %>'></asp:Label>
                                                <asp:Label ID="lbl_isCheck" Visible="false" runat="server" Text='<%# Eval("isCheck") %>'></asp:Label>
                                                <asp:Label ID="lbl_depositcdpid" Visible="false" runat="server" Text='<%# Eval("depositcdpid") %>'></asp:Label>
                                                <asp:Label ID="lbldailyrunstopid" Visible="false" runat="server" Text='<%# Eval("dailyrunstopid") %>'></asp:Label>
                                                <asp:Label ID="lblstopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("stopname") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Run Date">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_rundate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("rundate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Dep. Slip No" HeaderStyle-Wrap="True">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_depslipno" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("depslipno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical Amt">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupamount_actual" runat="server" class="amt" CssClass="normalTextSmaller"
                                                    Text='<%# Eval("pickupamount_actual") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Deposit Pickup Amt">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupamount_depslip" runat="server" CssClass="normalTextSmaller"
                                                    Visible="true" Text='<%# Eval("pickupamount_depslip") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Route No">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_routeno" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("routeno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ServiceType" >
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_servicetype" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("servicetype") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="BilltoCustomer" >
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_billtocust" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("billtocustomer") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Type">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_stoptypename" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("StopTypeName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="rdbBurial_CIT" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </td>
            </tr>
        </table>
    </div>
</asp:Panel>

<asp:HiddenField ID="HiddenDiscrPickups" runat="server" />
<ajaxToolkit:ModalPopupExtender ID="ModalpopupDiscrPickups" runat="server" BackgroundCssClass="ModalPopupBG"
    TargetControlID="HiddenDiscrPickups" CancelControlID="btncancel3" PopupDragHandleControlID="movable"
    PopupControlID="DiscrPickupPanel" RepositionMode="RepositionOnWindowResizeAndScroll">
</ajaxToolkit:ModalPopupExtender>
<asp:Panel ID="DiscrPickupPanel" Style="display: none; position: absolute;" runat="server">
    <div id="Div2">
        <table cellspacing="0" runat="server" id="table1" cellpadding="0" border="0"
            class="tan-border" style="border: Solid 3px #8caee1; width: 400px; height: 70%">
            <tr style="background-color: #8caee1;">
                <td colspan="8" style="height: 10%; color: White; font-weight: bold; font-size: larger"
                    align="left">
                    Select Discrepancy Pickups
                </td>
            </tr>
           
            <tr >
                <td valign="bottom">
                    <asp:Label ID="Label29" style="margin-left:50px" runat="server" Text="Branch:"></asp:Label>
                </td>
                <td>
                    &nbsp;<asp:Label ID="Label32" Visible ="false" runat="server" Text="Label"></asp:Label>
                </td>
                <td valign="bottom">
                    <asp:Label ID="Label30" Width="120px" runat="server" Text="Tot Phy Amount:"></asp:Label>
                </td>
                <td valign="bottom" colspan="4" >
                     &nbsp;  
                </td>
                
                <td valign="bottom" align="right" >
                    <asp:Button ID="Button1"  Width="70px" runat="server" Text="OK" OnClick="btndiscrOK_Click" />
                    <asp:Button ID="btncancel3" Style="margin-right: 50px;margin-top:10px" runat="server" Text="Cancel" OnClick="btnCancel3_Click" />
                </td>
            </tr>
            <tr>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel61" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="Branch_Discr" style="margin-left:50px" BorderWidth="0px" ReadOnly="true" Width="70%" runat="server"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    &nbsp;<asp:Label ID="Label44" Visible ="false" runat="server" Text="Label"></asp:Label>
                </td>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel62" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="Total_Amount_Discr" BorderWidth="0px" ReadOnly="true" Width="70%" runat="server"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td valign="top" colspan="4">
                    &nbsp;<%--<asp:Label ID="ErrorMessage" style="width:300px"  Visible ="false" runat="server" Text=""></asp:Label>--%></td>
               
            </tr>
            <tr>
                <td valign="bottom">
                    <asp:Label ID="Label35" style="margin-left:50px" runat="server" Text="From Date:"></asp:Label>
                </td>
                <td>
                    &nbsp;<asp:Label ID="Label51" Visible ="false" runat="server" Text="Label"></asp:Label>
                </td>
                <td valign="bottom">
                    <asp:Label ID="Label36" runat="server" Text="To Date:"></asp:Label>
                </td>
                <td valign="bottom">
                    <asp:Label ID="Label38" runat="server" Text="Branch:"></asp:Label>
                </td>
                <td colspan="4" align="left">
                   
                </td>
               
            </tr>
            <tr>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel66" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="DiscrFromDate" style="margin-left:50px" Width="70%" runat="server"></asp:TextBox>
                               <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="DiscrFromDate" TargetControlID="DiscrFromDate">
                            </ajaxToolkit:CalendarExtender>
                        </ContentTemplate>
                     
                    </asp:UpdatePanel>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel67" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="DiscrTodate"  Width="70%" runat="server"></asp:TextBox>
                             <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="DiscrTodate" TargetControlID="DiscrTodate">
                            </ajaxToolkit:CalendarExtender>
                        </ContentTemplate>
                       
                    </asp:UpdatePanel>
                </td>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel68" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddldiscrbranch" Width="120" runat="server">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    &nbsp;
                </td>
                <td valign="top">
                    &nbsp;
                </td>
                <td valign="top" align="right">
                    &nbsp;
                </td>
                <td align="right">
                    <asp:Button ID="btnSearch_Discr" Style="margin-right: 50px"  runat="server" Text="Search" OnClick="btnDiscrSearch_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="8">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="4" style="font-weight: bold; font-size: larger">
                    <asp:Label Style="margin-left: 50px" ID="Label43" runat="server" Text="Burial Discrepancy Pickup:"></asp:Label>
                  
                </td>
                <td>
                    &nbsp;
                </td>
                <td colspan="3" style="font-weight: bold; font-size: larger">
                    <asp:Label ID="Label45" runat="server" Text="Selected Pickup:">  </asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                 
                    <div style="width: 400px; margin-left: 50px; border: 2px solid gray; height: 200px;
                        max-height: 200px; overflow: scroll">
                        <asp:UpdatePanel ID="UpdatePanel71" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gridDiscrPickups" DataKeyNames="discr_Cdpid" Width="250%" 
                                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                    ShowFooter="true"  AutoGenerateColumns="False" 
                                    OnRowDataBound ="gridDiscrPickups_RowDataBound" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="false" runat="server" 
                                    onrowediting="gridDiscrPickups_RowEditing">
                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="gray" CssClass="grid-header" />
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width=".5%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width=".5%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAllDiscr" ToolTip="Select All" Text='<%# Eval("discr_Cdpid") %>'
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckRowDiscr" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Name" >
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                             <asp:Label ID="lbl_depositDiscrmappingid" Visible="false" runat="server" Text='<%# Eval("depositDiscrmappingid") %>'></asp:Label>
                                                <asp:Label ID="lbl_Cdpid" Visible="false" runat="server" Text='<%# Eval("depositcdpid") %>'></asp:Label>
                                                <asp:Label ID="lbl_cdpdisid" Visible="false" runat="server" Text='<%# Eval("discr_Cdpid") %>'></asp:Label>
                                                <asp:Label ID="lbl_stopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("stopname") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       
                                        <asp:TemplateField HeaderText="Run Date">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupdate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("pickupdate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Discr." HeaderStyle-Wrap="True">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_TOTAL_dISCREPANCY" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Discr_Total_Amt") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remaining Discr." >
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Remaining_Amt"  runat="server" class="amt" CssClass="txtclass0 normalTextSmaller"
                                                    Text='<%# Eval("Remaining_Amt") %>'></asp:Label>
                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="1000">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            
                                             <ItemTemplate>
                                                 <asp:TextBox ID="txt_THOUSAND" CssClass ="txtclass1000 AllowNumber"  Text='<%# Eval("N1000") %>' Width ="80px" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                          
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="500">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                  <asp:TextBox ID="txt_FIVEHUNDRED"  CssClass ="txtclass500 AllowNumber" Text='<%# Eval("N500") %>'  Width ="80px" runat="server"></asp:TextBox>
                      
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="100">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:TextBox ID="txt_HUNDRED"  CssClass ="txtclass100 AllowNumber" Text='<%# Eval("N100") %>'   Width ="80px" runat="server"></asp:TextBox>
                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="50">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:TextBox ID="txt_FIFTY"  CssClass ="txtclass50 AllowNumber" Text='<%# Eval("N50") %>' Width ="80px"  runat="server"></asp:TextBox>
                                               
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="20">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                              <asp:TextBox ID="txt_TWENTY"  CssClass ="txtclass20 AllowNumber" Text='<%# Eval("N20") %>' Width ="80px"  runat="server"></asp:TextBox>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="10">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                     <asp:TextBox ID="txt_TEN"  CssClass ="txtclass10 AllowNumber" Text='<%# Eval("N10") %>' Width ="80px"   runat="server"></asp:TextBox>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="5">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                               <asp:TextBox ID="txt_FIVE"  CssClass ="txtclass5 AllowNumber" Text='<%# Eval("N5") %>' Width ="80px" runat="server"></asp:TextBox>

                                              
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="2">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                             <asp:TextBox ID="txt_TWO"  CssClass ="txtclass2 AllowNumber" Text='<%# Eval("N2") %>' Width ="80px"   runat="server"></asp:TextBox>

                                         
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField HeaderText="1">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                             <asp:TextBox ID="txt_ONE"  CssClass ="txtclass1 AllowNumber" Text='<%# Eval("N1") %>' Width ="80px" runat="server"></asp:TextBox>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                              
                                          
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnRightDiscr" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLeftDiscr" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnSearch_Discr" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="rdbBurial_CIT" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                       <%--  <asp:UpdateProgress ID="UpdateProgress1"  DynamicLayout="true" runat="server">
                                            <ProgressTemplate>
                                               <div class="modal2">
                                                    <div class="center2">
                                                  
                                                     <asp:Image ID="imgProgress3" AlternateText="Please Wait...." ImageUrl="~/Images/progress2.gif" runat="server" />
                                                     </div>
                                                      </div>
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>--%>
                    </div>
                </td>
                <td align="center">
                    <asp:Button ID="btnRightDiscr" style="margin-left:5px;margin-right:5px;" runat="server" Text=">>" OnClick="btnRightDiscr_Click" />
                    <br />
                    <br />
                    <asp:Button ID="btnLeftDiscr" style="margin-left:5px;margin-right:5px;" runat="server" Text="<<" OnClick="btnLeftDiscr_Click" />
                </td>
                <td colspan="3">
                    <div style="width: 400px; margin-right: 50px; border: 2px solid gray; height: 200px;
                        max-height: 200px; overflow: scroll">
                        <asp:UpdatePanel ID="UpdatePanel72" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gridDiscrSelected" Width="250%" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                    ShowFooter="true"  AutoGenerateColumns="False" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="false" runat="server">
                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="gray" CssClass="grid-header" />
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                                     <Columns>
                                        <asp:TemplateField>
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black"  BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width=".5%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width=".5%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAllSelected_Dis" ToolTip="Select All" Text='<%# Eval("discr_Cdpid") %>'
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckRowSelected_Dis" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Name">
                                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid"  ForeColor="Black"  BorderWidth="1 px" CssClass="grid-header"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                               <asp:Label ID="lbl_depositDiscrmappingid" Visible="false" runat="server" Text='<%# Eval("depositDiscrmappingid") %>'></asp:Label>
                                                <asp:Label ID="lbl_Cdpid" Visible="false" runat="server" Text='<%# Eval("depositcdpid") %>'></asp:Label>
                                                <asp:Label ID="lbl_cdpdisid" Visible="false" runat="server" Text='<%# Eval("discr_Cdpid") %>'></asp:Label>
                                                <asp:Label ID="lbl_stopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("stopname") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       
                                        <asp:TemplateField HeaderText="Run Date">
                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header"  ForeColor="Black"  BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupdate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("pickupdate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Discr." HeaderStyle-Wrap="True">
                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header"  ForeColor="Black"  BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_TOTAL_dISCREPANCY" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Discr_Total_Amt") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remaining Discr.">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Remaining_Amt" runat="server" class="amt" CssClass="normalTextSmaller"
                                                    Text='<%# Eval("Remaining_Amt") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="1000">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            
                                             <ItemTemplate>
                                                 <asp:Label ID="lbl_THOUSAND" runat="server" Width ="80px" Text='<%# Eval("N1000") %>' ></asp:Label>
                                            
                                            </ItemTemplate>
                                          
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="500">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                  
                                                   <asp:Label ID="lbl_FIVEHUNDRED" runat="server" Width ="80px" Text='<%# Eval("N500") %>' ></asp:Label>
                                            
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="100">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                             
                                                  <asp:Label ID="lbl_HUNDRED" runat="server" Width ="80px" Text='<%# Eval("N100") %>' ></asp:Label>
                                            
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="50" >
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                
                                                <asp:Label ID="lbl_FIFTY" runat="server" Width ="80px" Text='<%# Eval("N50") %>' ></asp:Label>
                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="20">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                            
                                               <asp:Label ID="lbl_TWENTY" runat="server" Width ="80px" Text='<%# Eval("N20") %>' ></asp:Label>
                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="10" >
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                               
                                                      <asp:Label ID="lbl_TEN" runat="server" Width ="80px" Text='<%# Eval("N10") %>' ></asp:Label>
                                           
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="5">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                               
                                                      <asp:Label ID="lbl_FIVE" runat="server" Width ="80px" Text='<%# Eval("N5") %>' ></asp:Label>
                                           
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="2">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                               <asp:Label ID="lbl_TWO" runat="server" Width ="80px" Text='<%# Eval("N2") %>' ></asp:Label>
                                           
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField HeaderText="1" >
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black"  CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                            
                                               <asp:Label ID="lbl_ONE" runat="server" Width ="80px" Text='<%# Eval("N1") %>' ></asp:Label>
                                           
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                              <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnRightDiscr" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLeftDiscr" EventName="Click" />
                          
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="8">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="8" style="height: 10%; font-weight: bold; font-size: larger" align="left">
                    <asp:Label Style="margin-left: 50px" ID="Label46" runat="server" Text="Selected Pickups Burial:"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="8">
                    <div style="width: 830px; margin-left: 50px; border: 2px solid gray; height: 200px;
                        max-height: 200px; overflow: scroll">
                        <asp:UpdatePanel ID="UpdatePanel73" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="GridDiscrEntered" Width="250%" HeaderStyle-BackColor="#eeeeee"
                                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                                    AllowSorting="True" BorderColor="#ffffff" AllowPaging="false" OnRowDataBound="GrdBurialSelected_RowDataBound"
                                    runat="server">
                                    <HeaderStyle Font-Bold="True" Width="80px" ForeColor="Black" CssClass="grid-header"  BorderColor="gray"  />
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                                     <Columns>
                                        <asp:TemplateField>
                                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                Width=".5%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width=".5%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAllSelected" ToolTip="Select All" Text='<%# Eval("discr_Cdpid") %>'
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckRowSelected" Checked ="true"  runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Name">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                               <asp:Label ID="lbl_depositDiscrmappingid" Visible="false" runat="server" Text='<%# Eval("depositDiscrmappingid") %>'></asp:Label>
                                                <asp:Label ID="lbl_Cdpid" Visible="false" runat="server" Text='<%# Eval("depositcdpid") %>'></asp:Label>
                                                <asp:Label ID="lbl_cdpdisid" Visible="false" runat="server" Text='<%# Eval("discr_Cdpid") %>'></asp:Label>
                                                <asp:Label ID="lbl_stopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("stopname") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       
                                        <asp:TemplateField HeaderText="Run Date">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black" CssClass="grid-header"  BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupdate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("pickupdate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Discr." HeaderStyle-Wrap="True" >
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black" CssClass="grid-header"  BorderStyle="Solid" BorderWidth="1 px"
                                                Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_TOTAL_dISCREPANCY" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Discr_Total_Amt") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remaining Discr.">
                                            <HeaderStyle HorizontalAlign="left"  ForeColor="Black" CssClass="grid-header"  BorderStyle="Solid" BorderWidth="1 px"
                                                Width="4%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Remaining_Amt" runat="server" class="amt" CssClass="normalTextSmaller"
                                                    Text='<%# Eval("Remaining_Amt") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="1000" >
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            
                                             <ItemTemplate>
                                                 <asp:Label ID="lbl_THOUSAND" runat="server" Width ="80px" Text='<%# Eval("N1000") %>' ></asp:Label>
                                            
                                            </ItemTemplate>
                                          
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="500">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                  
                                                   <asp:Label ID="lbl_FIVEHUNDRED" runat="server" Width ="80px" Text='<%# Eval("N500") %>' ></asp:Label>
                                            
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="100">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                             
                                                  <asp:Label ID="lbl_HUNDRED" runat="server" Width ="80px" Text='<%# Eval("N100") %>' ></asp:Label>
                                            
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="50">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                
                                                <asp:Label ID="lbl_FIFTY" runat="server" Width ="80px" Text='<%# Eval("N50") %>' ></asp:Label>
                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="20">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                            
                                               <asp:Label ID="lbl_TWENTY" runat="server" Width ="80px" Text='<%# Eval("N20") %>' ></asp:Label>
                                             
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="10">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                               
                                                      <asp:Label ID="lbl_TEN" runat="server" Width ="80px" Text='<%# Eval("N10") %>' ></asp:Label>
                                           
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="5">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                               
                                                      <asp:Label ID="lbl_FIVE" runat="server" Width ="80px" Text='<%# Eval("N5") %>' ></asp:Label>
                                           
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="2">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                               <asp:Label ID="lbl_TWO" runat="server" Width ="80px" Text='<%# Eval("N2") %>' ></asp:Label>
                                           
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField HeaderText="1">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                            
                                               <asp:Label ID="lbl_ONE" runat="server" Width ="80px" Text='<%# Eval("N1") %>' ></asp:Label>
                                           
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="rdbBurial_CIT" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </td>
            </tr>
        </table>
    </div>
</asp:Panel>

<asp:HiddenField ID="hdnDiscrpopup" runat="server" />
<ajaxToolkit:ModalPopupExtender ID="ModalPopupHdnDiscr" runat="server" BackgroundCssClass="ModalPopupBG"
    TargetControlID="hdnDiscrpopup" CancelControlID="btnclose" PopupDragHandleControlID="movable"
    PopupControlID="DiscrDialog" RepositionMode="RepositionOnWindowResizeAndScroll">
</ajaxToolkit:ModalPopupExtender>
<%--<asp:UpdatePanel ID="UpdatePanel61" runat="server">
            <ContentTemplate>--%>

<asp:Panel ID="DiscrDialog" Style="display: none; position: absolute;" runat="server">
    <div id="Div3">
        <table class="tan-border" style="border: Solid 3px #8caee1;" cellpadding="0"
            align="center" cellspacing="0" width="80%">
            <tr   align="center">
                <td colspan="12" style="font-weight: bold; border:Solid 1px Black; font-size: larger">
                    <asp:Label ID="Label31" runat="server" Text="Discrepancy Entry">  </asp:Label>
                </td>
            </tr>
                <tr >         
                             <td colspan="4" style="border:Solid 1px Black;" align="left" >
                                 Branch Name:
                                   <asp:Label ID="lblbranchname" runat="server" Text="#"></asp:Label></td>   
                             
                             <td colspan="4" style="border:Solid 1px Black;" align="left"  >
                                 Billing Cust:
                                 <asp:Label ID="LblBillingCust" runat="server" Text="#"></asp:Label></td>
                            
                             <td colspan="4" style="border:Solid 1px Black;" align="left" >
                                 
                                 Service Cust:
                                 <asp:Label ID="LblServiseCust" runat="server" Text="#"></asp:Label>
                           </td>
                           
                            
                </tr>
                
                
                <tr>         
                             
                             <td colspan="4" style="border:Solid 1px Black;" align="left"   >
                                STOP ID:
                                  <asp:Label ID="Lblstopid" runat="server" Text="#"></asp:Label></td>   
                            
                             <td colspan="4" style="border:Solid 1px Black;" align="left" >
                                PickUp Date:
                                 <asp:Label ID="Lblpickupdate" runat="server" Text="#"></asp:Label>
                             </td>
                             
                             <td colspan="4" style="border:Solid 1px Black;" align="left" >
                                 Deposit Slip No.:
                                 <asp:Label ID="LblDepNo" runat="server" Text="#"></asp:Label></td>
                             
                           
                            
                            
                </tr>
                
                
                   <tr>         
                          
                             <td colspan="4" style="border:Solid 1px Black;" align="left"   >
                                 Seal No.:
                                  <asp:Label ID="LblSealNo" runat="server" Text="#"></asp:Label></td>   
                             
                             <td colspan="4" style="border:Solid 1px Black;" align="left" >
                                 Actual Amt:
                                <%-- <asp:Label ID="LblScratchNo" runat="server" Text="#"></asp:Label>--%>
                                 <asp:Label ID="LblActualamount" runat="server" Text="#"></asp:Label>
                             </td>
                             
                             <td colspan="4" style="border:Solid 1px Black;" align="left"  >
                                 Deposit Slip Amt:
                                 <asp:Label ID="LblSlipAmt" runat="server" Text="#"></asp:Label></td>
                           
                            
                            
                </tr>
                <tr>
                 <td colspan="4" style="border:Solid 1px Black;" align="left"  >
                 &nbsp;
                 </td>
                  <td colspan="4" style="border:Solid 1px Black;" align="left"  >
                  Shortage: <asp:Label ID="lblDiff" runat="server" Text="#"></asp:Label>
                  </td>
                   <td colspan="4" style="border:Solid 1px Black;" align="left"  >
                   &nbsp;
                   </td>
             
                </tr>
                    <tr>
                    <td colspan="12" style="border:Solid 1px Black;" valign="top">_________________________________________________________________________________________________________________________________________</td> 
                </tr >
            

            <tr bgcolor="#D8D8D8">
                <td class="style7">
                    <b>Denomination    </b>
                </td>
                <td class="style1">
                    <b>1000</b>
                </td>
                <td class="style2">
                    <b>500</b>
                </td>
                <td class="style3">
                    <b>100</b>
                </td>
                <td class="style4">
                    <b>50</b>
                </td>
                <td class="style3">
                    <b>20</b>
                </td>
                <td class="style5">
                    <b>10</b>
                </td>
                <td class="style5">
                    <b>5</b>
                </td>
                <td class="style5">
                    <b>2</b>
                </td>
                <td class="style5">
                    <b>1</b>
                </td>
                <td class="style6">
                    <b>No. of Pieces</b>
                </td>
                <td>
                   <b> Total Amt.</b>
                </td>
            </tr>
            <tr >
                <td >
                    <b><span>Mutilated(M):</span></b>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text1000M" Width="80px" TabIndex="1" MaxLength="9"
                                ></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style2">
                    <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text500M" TabIndex="2" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel16" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text100M" Width="80px" MaxLength="9" TabIndex="3"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style4">
                    <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text50M" Width="80px" MaxLength="9" TabIndex="4"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style3">
                    <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text20M" Width="80px" MaxLength="9" TabIndex="5"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text10M" TabIndex="6" MaxLength="9" 
                                Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text5M" TabIndex="6" MaxLength="9" 
                                Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel21" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text2M" TabIndex="6" MaxLength="9" 
                                Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel22" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text1M" TabIndex="6" MaxLength="9" 
                                Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style6">
                    <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="TextBoxMNotes" MaxLength="9" Width="100px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="TextBoxMAmt" Width="100px" Style="margin-left: 0px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="style7">
                    <b><span >CounterFiet(F):</span></b>
                </td>
                <td class="style1">
                    <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text1000C" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style2">
                    <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text500C" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style3">
                    <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text100C" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style4">
                    <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text50C" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style3">
                    <asp:UpdatePanel ID="UpdatePanel60" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text20C" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel29" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text10C" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel30" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text5C" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text2C" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel32" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text1C" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style6">
                    <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="TextBoxNotesF" MaxLength="9" Width="100px" ></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="TextBoxAmtF" MaxLength="9" Width="100px" ></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="style7">
                    <b><span >Short:</span></b>
                    <%--    <asp:RadioButton ID="RDShort" GroupName="RD" AutoPostBack="true" runat="server" Text="Short"  Font-Bold="true" />--%>
                </td>
                <td class="style1">
                    <asp:UpdatePanel ID="UpdatePanel35" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text1000s" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style2">
                    <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text500s" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style3">
                    <asp:UpdatePanel ID="UpdatePanel37" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text100s" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style4">
                    <asp:UpdatePanel ID="UpdatePanel38" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text50s" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style3">
                    <asp:UpdatePanel ID="UpdatePanel39" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text20s" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel40" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text10s" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel41" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text5s" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel42" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text2s" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel43" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text1s" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style6">
                    <asp:UpdatePanel ID="UpdatePanel44" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="TextBoxNotes" MaxLength="9" Width="100px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel45" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="TextBoxAmts" MaxLength="9" Width="100px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="style7">
                    <b><span >Excess:</span></b>
                    <%--    <asp:RadioButton ID="RDExcess" GroupName="RD" AutoPostBack="true" runat="server" Font-Bold="true"    Text="Excess" />--%>
                </td>
                <td class="style1">
                    <asp:UpdatePanel ID="UpdatePanel46" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text1000e" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style2">
                    <asp:UpdatePanel ID="UpdatePanel47" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text500e" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style3">
                    <asp:UpdatePanel ID="UpdatePanel48" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text100e" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style4">
                    <asp:UpdatePanel ID="UpdatePanel49" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text50e" Width="80px" MaxLength="9"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style3">
                    <asp:UpdatePanel ID="UpdatePanel50" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text20e" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel51" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text10e" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel52" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text5e" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel53" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text2e" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style5">
                    <asp:UpdatePanel ID="UpdatePanel54" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="Text1e" MaxLength="9" Width="80px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="style6">
                    <asp:UpdatePanel ID="UpdatePanel55" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="TextBoxNotee" MaxLength="9" Width="100px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel56" runat="server">
                        <ContentTemplate>
                            <asp:TextBox runat="server" ID="TextBoxAmtExcess" MaxLength="9" Width="100px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="style7">
                    <b><span >Remarks:</span></b>
                </td>
                <td colspan="5">
                    <asp:UpdatePanel ID="UpdatePanel57" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="TxtRemarks" MaxLength="500" Height="97px" TextMode="MultiLine" runat="server"
                                Width="249px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td valign="bottom" class="style4">
                    &nbsp;
                </td>
                <td valign="top" class="style3">
                    &nbsp;
                </td>
                <td valign="top" class="style5">
                    <br />
                </td>
                <td valign="top" class="style6">
                    <b>Total:</b>
                </td>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel58" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtdsnote" runat="server" Width="100px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td valign="top">
                    <asp:UpdatePanel ID="UpdatePanel59" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtdsnoteamt" runat="server"  Width="100px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="12">
                    <asp:Button ID="BtndiscrSubmit" runat="server" Text="Submit"  OnClick="BtndiscrSubmit_Click"
                        Width="61px" />
                    <asp:Button ID="btnclose" runat="server" Text="Close" />
                    </td> 
            </tr>
        </table>
    </div>
</asp:Panel>
                <%--<asp:UpdateProgress ID="UpdateProgress3" AssociatedUpdatePanelID ="UpdatePanel61" runat="server">
                <ProgressTemplate>
                                                   <div class="modal">
                                                    <div class="center1">
                                                     <asp:Image ID="imgProgress1" ImageUrl="~/Images/progress2.gif" runat="server" />
                                                     </div>
                                                      </div>
                </ProgressTemplate>
                </asp:UpdateProgress>
 </ContentTemplate>
        </asp:UpdatePanel>
        --%>


        <asp:HiddenField ID="hdnUploadPhoto" runat="server" />
<ajaxToolkit:ModalPopupExtender ID="ModalPopupUploadPImage" runat="server" BackgroundCssClass="ModalPopupBG"
    TargetControlID="hdnUploadPhoto" CancelControlID="btnclose1" PopupDragHandleControlID="movable"
    PopupControlID="PanelUploadImage" RepositionMode="RepositionOnWindowResizeAndScroll">
</ajaxToolkit:ModalPopupExtender>

<asp:Panel ID="PanelUploadImage" Style="display: none; position: absolute;" runat="server">
    <div id="Div4">
    <table border="1" class="tan-border" style="border: Solid 3px #8caee1;" cellpadding="0"
            align="center" cellspacing="0" width="70%">
            <tr align="center" style="background-color: #8caee1;">
                <td colspan="2" style="font-weight: bold; font-size: larger">
                    <asp:Label ID="Label25" runat="server" Text="Upload Image">  </asp:Label>
                </td>
            </tr>
            <tr>
            <td >
                <asp:Label ID="Label33" runat="server" Text="Click On browse to select file :"></asp:Label>
            </td>
            <td  align ="right">
     <%--        <input type= "File" id="upldImage" onchange="settext(this.value);"  runat="server" name="fileUpload" />--%>
                <asp:FileUpload ID="upldImage"  onchange="settext(this.value);"  runat="server" />
                </td>
            </tr>
            <tr>
             <td colspan="2">
                <asp:TextBox runat ="server" TextMode ="MultiLine" style="height:150px" Width ="70%" ID = "listofimage"></asp:TextBox>
              
             </td>
            </tr>
            <tr>
            <td align="center"  colspan="2">
                <asp:Button ID="btnUpload_Submit" OnClick="btnUpload_Submit_Click"  runat="server" Text="Submit" />
                <asp:Button ID="btnclose1" runat="server" Text="Cancel" />
            </td>
            </tr>
            </table>
      </div>
</asp:Panel>

        <asp:HiddenField ID="hdnMove" runat="server" />
<ajaxToolkit:ModalPopupExtender ID="ModalpoupMove" runat="server" BackgroundCssClass="ModalPopupBG"
    TargetControlID="hdnMove" CancelControlID="btnclosemove"   PopupDragHandleControlID="movable"
    PopupControlID="PanelmoveClientCode" RepositionMode="RepositionOnWindowResizeAndScroll">
</ajaxToolkit:ModalPopupExtender>
<asp:Panel ID="PanelmoveClientCode" Style="display: none; position: absolute;" runat="server">
    <div id="Div5">
    <table style="border:1px solid black;height:200px;" class="tan-border" cellpadding="0"
            align="center" cellspacing="0"   width="70%">
            <tr align="left" style="background-color:#8caee1;">
                <td colspan="2" style="font-weight: bold; font-size: larger">
                    <asp:Label ID="Label47" runat="server" Text="Move Client Code">  </asp:Label>
                </td>
            </tr>
            <tr align="left">
                <td align="left">
                    <asp:Label ID="Label42" runat="server" Text="From Client Code:">  </asp:Label>
                </td>
                <td align="left" >
                  <asp:Label ID="Label48" runat="server" Text="To Client Code:">  </asp:Label>
                </td>
            </tr>
            <tr>
            <td >
                <asp:DropDownList ID="ddlFrmClientCode" runat="server">
                </asp:DropDownList>
            </td>
            <td  align ="left">
                     <asp:DropDownList ID="ddltoClientCode" runat="server">
                </asp:DropDownList>
                </td>
            </tr>
            <tr>
             <td colspan="2" >
           <asp:GridView ID="GridMoveCC" Width="100%" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                    ShowFooter="false"  AutoGenerateColumns="False" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="false" runat="server">
                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="gray" CssClass="grid-header" />
                                    
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                VerticalAlign="Middle"></HeaderStyle>
                                                
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAllMove" ToolTip="Select All" runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CheckRowMove" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="Client Code">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                 VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" BorderWidth="0px"  CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                            <asp:Label ID="lblCdpid" Visible="false" runat="server" CssClass="normalTextSmaller" 
                                                    Text='<%#  Eval("cdpid") %>'></asp:Label>
                                             <asp:Label ID="lblclientcodeid" Visible="false" runat="server" CssClass="normalTextSmaller" 
                                                    Text='<%#  Eval("StopClientCodeId") %>'></asp:Label>
                                                <asp:Label ID="lblClientCode" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                    Text='<%#  Eval("ClientCode") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stop Name" >
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" BorderWidth="0px"  CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lblstopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("stopname") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                     
                                        <asp:TemplateField HeaderText="Dep. Slip No" HeaderStyle-Wrap="True">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" BorderWidth="0px"  CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbldepslipno" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("depslipno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="Seal No" HeaderStyle-Wrap="True">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" BorderWidth="0px"  CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_sealno" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("sealno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Deposit Amt">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                 VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top"  BorderWidth="0px" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupamount_actual" runat="server" class="amt" CssClass="normalTextSmaller"
                                                    Text='<%# Eval("pickupamount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      <%--  <asp:TemplateField HeaderText="Deposit Pickup Amt">
                                            <HeaderStyle HorizontalAlign="left" ForeColor="Black" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_pickupamount_depslip" runat="server" CssClass="normalTextSmaller"
                                                    Visible="true" Text='<%# Eval("pickupamount_depslip") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                      
                                      
                                    </Columns>
                                </asp:GridView>
              
             </td>
            </tr>
            <tr>
            <td align="center"  colspan="2">
                <asp:Button ID="btnMoveCC"  runat="server" Text="Change" OnClientClick="return CHECKCC();" onclick="btnMoveCC_Click"  />
                <asp:Button ID="btnclosemove" runat="server" Text="Cancel" />
            </td>
            </tr>
            </table>
      </div>
</asp:Panel>