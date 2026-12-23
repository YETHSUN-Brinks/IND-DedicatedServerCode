function savevalidation() {
    
    if ($("#txtTotal_Short").val() > 0 || $("#txtTotal_Excess").val() > 0) {
        var shorttotal = $("#txtTotal_Short").val();
        var excesstotal = $("#txtTotal_Excess").val();

        confirm("ShortTotal is '" + shorttotal + "' and ExcessTotal is '" + excesstotal + "' you want to save this record");
        return false;
    }
    return true;

}

//Declare lastSelectedRow globally
//var lastSelectedRow = null;

//function highlightRow(row) {
    
//    if (lastSelectedRow != null && lastSelectedRow !== row) {
//        lastSelectedRow.style.backgroundColor = '';
//    }

//    row.style.backgroundColor = 'red';

//    lastSelectedRow = row;
//}


function CheckFilter() {


    if ($('#txtDtPickup').val() == '') {
        alert("Please select Pickup Date")
        return false;
    }
    return true;
}

function ValidateTotalAmount() {

    return Validate1000Amount();


}

function Validate1000Amount() {
   

    if ($('#txtThousandRupee_P').val() == '' || $('#txtThousandRupee_P').val() == 0) {
        $('#txtThousandRupee_M').attr('readonly', true);
        $('#txtThousandRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtThousandRupee_M').attr('readonly', false);
        $('#txtThousandRupee_CF').attr('readonly', false);
    }

    //denom 1000 is have a denom 200 that save value denom 200
    if ($('#txtThousandRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtThousandRupee_M").val());
    }
    if ($('#txtThousandRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtThousandRupee_CF").val());
    }


    if ($('#txtThousandRupee_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txtThousandRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)


    if (vale < var1010) {
        alert("Please Enter proper in Rs 200 denomination")
        return false;

    }


    if ($('#txtFiveHundradeRupee_M').val() == '') {
        var valaa = 0;
    }
    else {
        var valaa = parseInt($("#txtFiveHundradeRupee_M").val());
    }
    if ($('#txtFiveHundradeRupee_CF').val() == '') {
        var valbb = 0;
    }
    else {
        var valbb = parseInt($("#txtFiveHundradeRupee_CF").val());
    }
    if ($('#txtFiveHundradeRupee_Short').val() == '') {
        var valcc = 0;
    }
    else {
        var valcc = parseInt($("#txtFiveHundradeRupee_Short").val());
    }

    if ($('#txtFiveHundredRupee').val() == '') {
        var valdd = 0;
    }
    else {
        var valdd = parseInt($("#txtFiveHundredRupee").val());
    }


    if ($('#txtFiveHundredRupee_P').val() == '') {
        var valee = 0;
    }
    else {
        var valee = parseInt($("#txtFiveHundredRupee_P").val());
    }

    var var1010 = parseInt(valaa + valbb)



    if (valee < var1010) {
        alert("Please Enter proper in Rs 500  denomination")
        return false;

    }

    //return true;
    if ($('#txtTwoThousandRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtTwoThousandRupee_M").val());
    }
    if ($('#txtTwoThousandRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtTwoThousandRupee_CF").val());
    }
    if ($('#txtTwoThousandRupee_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txtTwoThousandRupee_Short").val());
    }

    if ($('#txtTwoThousandRupee').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txtTwoThousandRupee").val());
    }


    if ($('#txtTwoThousandRupee_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txtTwoThousandRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)

    altert(vale);
    alert(var1010);

    if (vale < var1010) {
        alert("Please Enter proper in Rs 2000 denomination")
        return false;

    }

    // return true;100
    if ($('#txtHundredRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtHundredRupee_M").val());
    }
    if ($('#txtHundredRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtHundredRupee_CF").val());
    }
    if ($('#txtHundredRupee_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txtHundredRupee_Short").val());
    }

    if ($('#txtHundredRupee').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txtHundredRupee").val());
    }


    if ($('#txtHundredRupee_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txtHundredRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)



    if (vale < var1010) {
        alert("Please Enter proper in Rs 100 denomination")
        return false;

    }

    // Forb 50 denomination

    if ($('#txtFiftyRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtFiftyRupee_M").val());
    }
    if ($('#txtFiftyRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtFiftyRupee_CF").val());
    }
    if ($('#txtFiftyRupee_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txtFiftyRupee_Short").val());
    }

    if ($('#txtFiftyRupee').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txtFiftyRupee").val());
    }


    if ($('#txtFiftyRupee_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txtFiftyRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)



    if (vale < var1010) {
        alert("Please Enter proper in Rs 50 denomination")
        return false;

    }


    // Forb 20 denomination

    if ($('#txtTwentyRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtTwentyRupee_M").val());
    }
    if ($('#txtTwentyRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtTwentyRupee_CF").val());
    }
    if ($('#txtTwentyRupee_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txtTwentyRupee_Short").val());
    }

    if ($('#txtTwentyRupee').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txtTwentyRupee").val());
    }


    if ($('#txtTwentyRupee_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txtTwentyRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)



    if (vale < var1010) {
        alert("Please Enter proper in Rs 20 denomination")
        return false;

    }

    // Forb 10 denomination

    if ($('#txtTenRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtTenRupee_M").val());
    }
    if ($('#txtTenRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtTenRupee_CF").val());
    }
    if ($('#txtTenRupee_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txtTenRupee_Short").val());
    }

    if ($('#txtTenRupee').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txtTenRupee").val());
    }


    if ($('#txtTenRupee_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txtTenRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {
        alert("Please Enter proper in Rs 10 denomination")
        return false;

    }

    // For 5 Denomination

    if ($('#txtFiveRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtFiveRupee_M").val());
    }
    if ($('#txtFiveRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtFiveRupee_CF").val());
    }
    if ($('#txtFiveRupee_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txtFiveRupee_Short").val());
    }

    if ($('#txtFiveRupee').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txtFiveRupee").val());
    }


    if ($('#txtFiveRupee_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txtFiveRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in RS 5 denomination")
        return false;

    }

    // For 2 Denomination

    if ($('#txtTwoRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtTwoRupee_M").val());
    }
    if ($('#txtTwoRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtTwoRupee_CF").val());
    }
    if ($('#txtTwoRupee_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txtTwoRupee_Short").val());
    }

    if ($('#txtTwoRupee').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txtTwoRupee").val());
    }


    if ($('#txtTwoRupee_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txtTwoRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in  Rs. 2 denomination")
        return false;

    }

    // For 1 RS
    if ($('#txtOneRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtOneRupee_M").val());
    }
    if ($('#txtOneRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtOneRupee_CF").val());
    }
    if ($('#txtOneRupee_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txtOneRupee_Short").val());
    }

    if ($('#txtOneRupee').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txtOneRupee").val());
    }


    if ($('#txtOneRupee_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txtOneRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in Rs. 1 denomination")
        return false;

    }

    //10 Coin
    if ($('#txt10Coin_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt10Coin_M").val());
    }
    if ($('#txt10Coin_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt10Coin_CF").val());
    }
    if ($('#txt10Coin_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txt10Coin_Short").val());
    }

    if ($('#txt10Coin').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txt10Coin").val());
    }


    if ($('#txt10Coin_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txt10Coin_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in Rs. 10 Coin denomination")
        return false;

    }

    // 5 Coin

    if ($('#txt5Coin_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt5Coin_M").val());
    }
    if ($('#txt5Coin_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt5Coin_CF").val());
    }
    if ($('#txt5Coin_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txt5Coin_Short").val());
    }

    if ($('#txt5Coin').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txt5Coin").val());
    }


    if ($('#txt5Coin_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txt5Coin_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in Rs. 5 Coin denomination")
        return false;

    }

    // 2 Coin

    if ($('#txt2Coin_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt2Coin_M").val());
    }
    if ($('#txt5Coin_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt2Coin_CF").val());
    }
    if ($('#txt2Coin_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txt2Coin_Short").val());
    }

    if ($('#txt2Coin').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txt2Coin").val());
    }


    if ($('#txt2Coin_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txt2Coin_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in Rs. 2 Coin denomination")
        return false;

    }

    // 1 Coin

    if ($('#txt1Coin_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt1Coin_M").val());
    }
    if ($('#txt1Coin_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt1Coin_CF").val());
    }
    if ($('#txt1Coin_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txt1Coin_Short").val());
    }

    if ($('#txt1Coin').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txt1Coin").val());
    }


    if ($('#txt1Coin_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txt1Coin_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in Rs. 1 Coin denomination")
        return false;

    }

    // 50 paisa

    if ($('#txt50paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt50paisa_M").val());
    }
    if ($('#txt50paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt50paisa_CF").val());
    }
    if ($('#txt50paisa_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txt50paisa_Short").val());
    }

    if ($('#txt50paisa').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txt50paisa").val());
    }


    if ($('#txt50paisa_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txt50paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {


        alert("Please Enter proper Amount in Rs.50 paisa denomination")
        return false;

    }


    // 25 paisa

    if ($('#txt25paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt25paisa_M").val());
    }
    if ($('#txt25paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt25paisa_CF").val());
    }
    if ($('#txt25paisa_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txt25paisa_Short").val());
    }

    if ($('#txt25paisa').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txt25paisa").val());
    }


    if ($('#txt25paisa_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txt25paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in Rs.25 paisa denomination")
        return false;

    }

    // txt20paisa 
    if ($('#txt20paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt20paisa_M").val());
    }
    if ($('#txt20paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt20paisa_CF").val());
    }
    if ($('#txt20paisa_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txt20paisa_Short").val());
    }

    if ($('#txt20paisa').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txt20paisa").val());
    }


    if ($('#txt20paisa_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txt20paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in Rs.20 paisa denomination")
        return false;

    }


    // txt10 paisa 
    if ($('#txt10paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt10paisa_M").val());
    }
    if ($('#txt10paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt10paisa_CF").val());
    }
    if ($('#txt10paisa_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txt10paisa_Short").val());
    }

    if ($('#txt10paisa').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txt10paisa").val());
    }


    if ($('#txt10paisa_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txt10paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in Rs.10 paisa denomination")
        return false;

    }

    // txt10 paisa 
    if ($('#txt5paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt5paisa_M").val());
    }
    if ($('#txt5paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt5paisa_CF").val());
    }
    if ($('#txt5paisa_Short').val() == '') {
        var valc = 0;
    }
    else {
        var valc = parseInt($("#txt5paisa_Short").val());
    }

    if ($('#txt5paisa').val() == '') {
        var vald = 0;
    }
    else {
        var vald = parseInt($("#txt5paisa").val());
    }


    if ($('#txt5paisa_P').val() == '') {
        var vale = 0;
    }
    else {
        var vale = parseInt($("#txt5paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if (vale < var1010) {

        alert("Please Enter proper Amount in Rs.5 paisa denomination")
        return false;
    }

    if ($('#txtTwoThousandRupee_TP').val() > 0 && $('#txtTwoThousandRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 2000 Denomination")
        return false;

    }
    if ($('#txtThousandRupee_TP').val() > 0 && $('#txtThousandRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 200 Denomination")
        return false;

    }
    if ($('#txtFiveHundradeRupee_TP').val() > 0 && $('#txtFiveHundradeRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 500 Denomination")
        return false;

    }
    if ($('#txtHundredRupee_TP').val() > 0 && $('#txtHundredRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 100 Denomination")
        return false;

    }
    if ($('#txtFiftyRupee_TP').val() > 0 && $('#txtFiftyRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 50 Denomination")
        return false;

    }
    if ($('#txtTwentyRupee_TP').val() > 0 && $('#txtTwentyRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 20 Denomination")
        return false;

    }
    if ($('#txtTenRupee_TP').val() > 0 && $('#txtTenRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 10 Denomination")
        return false;

    }
    if ($('#txtFiveRupee_TP').val() > 0 && $('#txtFiveRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 5 Denomination")
        return false;

    }
    if ($('#txtTwoRupee_TP').val() > 0 && $('#txtTwoRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 2 Denomination")
        return false;

    }
    if ($('#txtOneRupee_TP').val() > 0 && $('#txtOneRupee_DRP').val() == '--select--') {

        alert("Please select Cash type in 1 Denomination")
        return false;

    }
    if ($('#txt10Coin_TP').val() > 0 && $('#txt10Coin_DRP').val() == '--select--') {

        alert("Please select Cash type in 10 coin Denomination")
        return false;

    }
    if ($('#txt5Coin_TP').val() > 0 && $('#txt5Coin_DRP').val() == '--select--') {

        alert("Please select Cash type in 5 coin Denomination")
        return false;

    }
    if ($('#txt2Coin_TP').val() > 0 && $('#txt2Coin_DRP').val() == '--select--') {

        alert("Please select Cash type in 2 coin Denomination")
        return false;

    }
    if ($('#txt1Coin_TP').val() > 0 && $('#txt1Coin_DRP').val() == '--select--') {

        alert("Please select Cash type in 1 coin Denomination")
        return false;

    }
    if ($('#txt50paisa_TP').val() > 0 && $('#txt50paisa_DRP').val() == '--select--') {

        alert("Please select Cash type in 50 paisa coin Denomination")
        return false;

    }
    if ($('#txt25paisa_TP').val() > 0 && $('#txt25paisa_DRP').val() == '--select--') {

        alert("Please select Cash type in 25 paisa coin Denomination")
        return false;

    }
    if ($('#txt20paisa_TP').val() > 0 && $('#txt20paisa_DRP').val() == '--select--') {

        alert("Please select Cash type in 20 paisa coin Denomination")
        return false;

    }
    if ($('#txt10paisa_TP').val() > 0 && $('#txt10paisa_DRP').val() == '--select--') {

        alert("Please select Cash type in 10 paisa coin Denomination")
        return false;

    }
    if ($('#txt5paisa_TP').val() > 0 && $('#txt5paisa_DRP').val() == '--select--') {

        alert("Please select Cash type in 5 paisa coin Denomination")
        return false;

    }

    var chksearch = '<%= Session["chkClickonGrid"] %>';

    if (chksearch == 0) {
        alert("Please select Pending seal ")
        return false;

    }

    var addedDate = '<%= Session["addedon"] %>';
    var addedTime = '<%= Session["addedonTime"] %>';


    if ($('#datepicker').val() == '') {
        alert("Please Enter DATE ")
        return false;

    }
    if ($('#timepicker').val() == '') {
        alert("Please Enter Time ")
        return false;

    }
    var dt = $('#datepicker').datepicker({ dateFormat: 'dd-mm-yy' }).val();
    var tm = $('#timepicker').datepicker({ dateFormat: 'hh-mm-ss' }).val();
    //        var dt = Date($("#datepicker").val());
    //        var tm = Date($("#timepicker").val());

    if (dt <= addedDate) {


        //                alert(" The start date should be greater than pickup date.")
        //                return false;

        if (tm < addedTime && dt <= addedDate) {

            alert(" The Start time and Date should be greater than pickup time.")
            return false;
        }


    }



    if ($('#txtCameraNo').val() == '') {
        alert("Please Enter Camera No ")
        return false;

    }

    //        if ($('#txtRemarks').val() == '') {
    //            alert("Please Enter remarks ")
    //            return false;

    //        }


    if ($("#txtTotal_Short").val() > 0 || $("#txtTotal_Excess").val() > 0) {
        var shorttotal = $("#txtTotal_Short").val();
        var excesstotal = $("#txtTotal_Excess").val();

        if (confirm("ShortTotal is '" + shorttotal + "' and ExcessTotal is '" + excesstotal + "' Are you sure save this data ?")) {


        }

        else {



            return false;

        }

    }
    else {

        if (confirm("Are you sure save this data ?")) {


        }

        else {



            return false;

        }


    }


    return true;


}

function functionx(evt) {
    if (evt.charCode > 31 && (evt.charCode < 48 || evt.charCode > 57)) {
        alert("Allow Only Numbers");
        return false;
    }
}
function ClearTextBox() {

    $("input[type=text]").val("");
    $("textarea").val("");

}

function ValidateAmount() {
  
   

    if ($('#txtThousandRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtThousandRupee_M").val());
    }
    if ($('#txtThousandRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtThousandRupee_CF").val());
    }

    if ($('#txtThousandRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtThousandRupee").val());
    }

    if ($('#txtThousandRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtThousandRupee_P").val());
    }

    var valshort = parseInt($('#txtThousandRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtThousandRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)


    $("#txtThousandRupee_Short").val(0);
    $("#txtThousandRupee_Excess").val(0);
    $("#txtThousandRupee_TP").val(0);
    $("#txtThousandRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtThousandRupee_Short").val(valDeposite - valPhy)
        $("#txtThousandRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtThousandRupee_TP').val()) || 0;
        $("#txtThousandRupee_TA").val(Math.abs(rate * 200))
    }
    if (valDeposite <= valPhy) {
        $("#txtThousandRupee_Excess").val(valPhy - valDeposite)
        $("#txtThousandRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtThousandRupee_TP').val()) || 0;
        $("#txtThousandRupee_TA").val(Math.abs(rate * 200))
    }


    if ($('#txtThousandRupee_P').val() < var1010) {

        $("#txtThousandRupee_M").addClass("style111");
        $("#txtThousandRupee_CF").addClass("style111");

    }
    else {

        $("#txtThousandRupee_M").removeClass("style111");
        $("#txtThousandRupee_CF").removeClass("style111");

    }

    if ($('#txtThousandRupee_P').val() == '' || $('#txtThousandRupee_P').val() == 0) {
        $('#txtThousandRupee_M').attr('readonly', true);
        $('#txtThousandRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtThousandRupee_M').attr('readonly', false);
        $('#txtThousandRupee_CF').attr('readonly', false);
    }

}

function Validate2000Amt() {


   
    
    if ($('#txtTwoThousandRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtTwoThousandRupee_M").val());
    }

    if ($('#txtTwoThousandRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtTwoThousandRupee_CF").val());
    }



    if ($('#txtTwoThousandRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtTwoThousandRupee").val());
    }


    if ($('#txtTwoThousandRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtTwoThousandRupee_P").val());
    }

    var valshort = parseInt($('#txtTwoThousandRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtTwoThousandRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txtTwoThousandRupee_Short").val(0);
    $("#txtTwoThousandRupee_Excess").val(0);
    $("#txtTwoThousandRupee_TP").val(0);
    $("#txtTwoThousandRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtTwoThousandRupee_Short").val(valDeposite - valPhy)
        $("#txtTwoThousandRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtTwoThousandRupee_TP').val()) || 0;
        $("#txtTwoThousandRupee_TA").val(Math.abs(rate * 2000))
    }
    if (valDeposite <= valPhy) {
        $("#txtTwoThousandRupee_Excess").val(valPhy - valDeposite)
        $("#txtTwoThousandRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtTwoThousandRupee_TP').val()) || 0;
        $("#txtTwoThousandRupee_TA").val(Math.abs(rate * 2000))
    }



    if ($('#txtTwoThousandRupee_P').val() < var1010) {

        $("#txtTwoThousandRupee_M").addClass("style111");
        $("#txtTwoThousandRupee_CF").addClass("style111");

    }
    else {
        $("#txtTwoThousandRupee_M").removeClass("style111");
        $("#txtTwoThousandRupee_CF").removeClass("style111");



    }

    if ($('#txtTwoThousandRupee_P').val() == '' || $('#txtTwoThousandRupee_P').val() == 0) {
        $('#txtTwoThousandRupee_M').attr('readonly', true);
        $('#txtTwoThousandRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtTwoThousandRupee_M').attr('readonly', false);
        $('#txtTwoThousandRupee_CF').attr('readonly', false);
    }

}

function ValidateAmount500() {

   
    

    if ($('#txtFiveHundradeRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtFiveHundradeRupee_M").val());
    }
    if ($('#txtFiveHundradeRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtFiveHundradeRupee_CF").val());
    }

    if ($('#txtFiveHundredRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtFiveHundredRupee_P").val());
    }

    if ($('#txtFiveHundredRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtFiveHundredRupee").val());
    }


    var valshort = parseInt($('#txtFiveHundradeRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtFiveHundradeRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)


    $("#txtFiveHundradeRupee_Short").val(0);
    $("#txtFiveHundradeRupee_Excess").val(0);
    $("#txtFiveHundradeRupee_TP").val(0);
    $("#txtFiveHundredRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtFiveHundradeRupee_Short").val(valDeposite - valPhy)
        $("#txtFiveHundradeRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtFiveHundradeRupee_TP').val()) || 0;
        $("#txtFiveHundradeRupee_TA").val(Math.abs(rate * 500))
    }
    if (valDeposite <= valPhy) {
        $("#txtFiveHundradeRupee_Excess").val(valPhy - valDeposite)
        $("#txtFiveHundradeRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtFiveHundradeRupee_TP').val()) || 0;
        $("#txtFiveHundradeRupee_TA").val(Math.abs(rate * 500))
    }


    if ($('#txtFiveHundredRupee_P').val() < var1010) {

        $("#txtFiveHundradeRupee_M").addClass("style111");
        $("#txtFiveHundradeRupee_CF").addClass("style111");


    }
    else {

        $("#txtFiveHundradeRupee_M").removeClass("style111");
        $("#txtFiveHundradeRupee_CF").removeClass("style111");

    }

    if ($('#txtFiveHundredRupee_P').val() == '' || $('#txtFiveHundredRupee_P').val() == 0) {
        $('#txtFiveHundradeRupee_M').attr('readonly', true);
        $('#txtFiveHundradeRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtFiveHundradeRupee_M').attr('readonly', false);
        $('#txtFiveHundradeRupee_CF').attr('readonly', false);
    }

}

function ValidateAmount100() {


   

    if ($('#txtHundredRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtHundredRupee_M").val());
    }
    if ($('#txtHundredRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtHundredRupee_CF").val());
    }

    if ($('#txtHundredRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtHundredRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)

    if ($('#txtHundredRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtHundredRupee").val());
    }



    var valshort = parseInt($('#txtHundredRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtHundredRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)


    $("#txtHundredRupee_Short").val(0);
    $("#txtHundredRupee_Excess").val(0);
    $("#txtHundredRupee_TP").val(0);
    $("#txtHundredRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtHundredRupee_Short").val(valDeposite - valPhy)
        $("#txtHundredRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtHundredRupee_TP').val()) || 0;
        $("#txtHundredRupee_TA").val(Math.abs(rate * 100))
    }
    if (valDeposite <= valPhy) {
        $("#txtHundredRupee_Excess").val(valPhy - valDeposite)
        $("#txtHundredRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtHundredRupee_TP').val()) || 0;
        $("#txtHundredRupee_TA").val(Math.abs(rate * 100))
    }




    if ($('#txtHundredRupee_P').val() < var1010) {

        $("#txtHundredRupee_M").addClass("style111");
        $("#txtHundredRupee_CF").addClass("style111");
    }
    else {

        $("#txtHundredRupee_M").removeClass("style111");
        $("#txtHundredRupee_CF").removeClass("style111");

    }

    if ($('#txtHundredRupee_P').val() == '' || $('#txtHundredRupee_P').val() == 0) {
        $('#txtHundredRupee_M').attr('readonly', true);
        $('#txtHundredRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtHundredRupee_M').attr('readonly', false);
        $('#txtHundredRupee_CF').attr('readonly', false);
    }

}

function ValidateAmount50() {

   

    if ($('#txtFiftyRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtFiftyRupee_M").val());
    }
    if ($('#txtFiftyRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtFiftyRupee_CF").val());
    }

    if ($('#txtFiftyRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtFiftyRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if ($('#txtFiftyRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtFiftyRupee").val());
    }



    var valshort = parseInt($('#txtFiftyRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtFiftyRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txtFiftyRupee_Short").val(0);
    $("#txtFiftyRupee_Excess").val(0);
    $("#txtFiftyRupee_TP").val(0);
    $("#txtFiftyRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtFiftyRupee_Short").val(valDeposite - valPhy)
        $("#txtFiftyRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtFiftyRupee_TP').val()) || 0;
        $("#txtFiftyRupee_TA").val(Math.abs(rate * 50))
    }
    if (valDeposite <= valPhy) {
        $("#txtFiftyRupee_Excess").val(valPhy - valDeposite)
        $("#txtFiftyRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtFiftyRupee_TP').val()) || 0;
        $("#txtFiftyRupee_TA").val(Math.abs(rate * 50))
    }

    if ($('#txtFiftyRupee_P').val() < var1010) {

        $("#txtFiftyRupee_M").addClass("style111");
        $("#txtFiftyRupee_CF").addClass("style111");

    }
    else {

        $("#txtFiftyRupee_M").removeClass("style111");
        $("#txtFiftyRupee_CF").removeClass("style111");

    }

    if ($('#txtFiftyRupee_P').val() == '' || $('#txtFiftyRupee_P').val() == 0) {
        $('#txtFiftyRupee_M').attr('readonly', true);
        $('#txtFiftyRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtFiftyRupee_M').attr('readonly', false);
        $('#txtFiftyRupee_CF').attr('readonly', false);
    }

}

function ValidateAmount20() {


   

    if ($('#txtTwentyRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtTwentyRupee_M").val());
    }
    if ($('#txtTwentyRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtTwentyRupee_CF").val());
    }

    if ($('#txtTwentyRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtTwentyRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if ($('#txtTwentyRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtTwentyRupee").val());
    }


    var valshort = parseInt($('#txtTwentyRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtTwentyRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)


    $("#txtTwentyRupee_Short").val(0);
    $("#txtTwentyRupee_Excess").val(0);
    $("#txtTwentyRupee_TP").val(0);
    $("#txtTwentyRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtTwentyRupee_Short").val(valDeposite - valPhy)
        $("#txtTwentyRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtTwentyRupee_TP').val()) || 0;
        $("#txtTwentyRupee_TA").val(Math.abs(rate * 20))
    }
    if (valDeposite <= valPhy) {
        $("#txtTwentyRupee_Excess").val(valPhy - valDeposite)
        $("#txtTwentyRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtTwentyRupee_TP').val()) || 0;
        $("#txtTwentyRupee_TA").val(Math.abs(rate * 20))
    }


    if ($('#txtTwentyRupee_P').val() < var1010) {

        $("#txtTwentyRupee_M").addClass("style111");
        $("#txtTwentyRupee_CF").addClass("style111");

    }
    else {

        $("#txtTwentyRupee_M").removeClass("style111");
        $("#txtTwentyRupee_CF").removeClass("style111");

    }

    if ($('#txtTwentyRupee_P').val() == '' || $('#txtTwentyRupee_P').val() == 0) {
        $('#txtTwentyRupee_M').attr('readonly', true);
        $('#txtTwentyRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtTwentyRupee_M').attr('readonly', false);
        $('#txtTwentyRupee_CF').attr('readonly', false);
    }

}

function ValidateAmount10() {

   

    if ($('#txtTenRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtTenRupee_M").val());
    }
    if ($('#txtTenRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtTenRupee_CF").val());
    }

    if ($('#txtTenRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtTenRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)

    if ($('#txtTenRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtTenRupee").val());
    }


    var valshort = parseInt($('#txtTenRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtTenRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txtTenRupee_Short").val(0);
    $("#txtTenRupee_Excess").val(0);
    $("#txtTenRupee_TP").val(0);
    $("#txtTenRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtTenRupee_Short").val(valDeposite - valPhy)
        $("#txtTenRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtTenRupee_TP').val()) || 0;
        $("#txtTenRupee_TA").val(Math.abs(rate * 10))
    }
    if (valDeposite <= valPhy) {
        $("#txtTenRupee_Excess").val(valPhy - valDeposite)
        $("#txtTenRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtTenRupee_TP').val()) || 0;
        $("#txtTenRupee_TA").val(Math.abs(rate * 10))
    }

    if ($('#txtTenRupee_P').val() < var1010) {

        $("#txtTenRupee_M").addClass("style111");
        $("#txtTenRupee_CF").addClass("style111");

    }
    else {

        $("#txtTenRupee_M").removeClass("style111");
        $("#txtTenRupee_CF").removeClass("style111");

    }

    if ($('#txtTenRupee_P').val() == '' || $('#txtTenRupee_P').val() == 0) {
        $('#txtTenRupee_M').attr('readonly', true);
        $('#txtTenRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtTenRupee_M').attr('readonly', false);
        $('#txtTenRupee_CF').attr('readonly', false);
    }

}

function ValidateAmount5() {

   

    if ($('#txtFiveRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtFiveRupee_M").val());
    }
    if ($('#txtFiveRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtFiveRupee_CF").val());
    }

    if ($('#txtFiveRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtFiveRupee_P").val());
    }

    if ($('#txtFiveRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtFiveRupee").val());
    }
    var valshort = parseInt($('#txtFiveRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtFiveRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txtFiveRupee_Short").val(0);
    $("#txtFiveRupee_Excess").val(0);
    $("#txtFiveRupee_TP").val(0);
    $("#txtFiveRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtFiveRupee_Short").val(valDeposite - valPhy)
        $("#txtFiveRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtFiveRupee_TP').val()) || 0;
        $("#txtFiveRupee_TA").val(Math.abs(rate * 5))
    }
    if (valDeposite <= valPhy) {
        $("#txtFiveRupee_Excess").val(valPhy - valDeposite)
        $("#txtFiveRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtFiveRupee_TP').val()) || 0;
        $("#txtFiveRupee_TA").val(Math.abs(rate * 5))
    }

    if ($('#txtFiveRupee').val() < var1010) {

        $("#txtFiveRupee_M").addClass("style111");
        $("#txtFiveRupee_CF").addClass("style111");

    }
    else {

        $("#txtFiveRupee_M").removeClass("style111");
        $("#txtFiveRupee_CF").removeClass("style111");

    }

    if ($('#txtFiveRupee_P').val() == '' || $('#txtFiveRupee_P').val() == 0) {
        $('#txtFiveRupee_M').attr('readonly', true);
        $('#txtFiveRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtFiveRupee_M').attr('readonly', false);
        $('#txtFiveRupee_CF').attr('readonly', false);
    }

}

function ValidateAmount2() {

    

    if ($('#txtTwoRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtTwoRupee_M").val());
    }
    if ($('#txtTwoRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtTwoRupee_CF").val());
    }


    if ($('#txtTwoRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtTwoRupee_P").val());
    }


    var var1010 = parseInt(vala + valb)

    if ($('#txtTwoRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtTwoRupee").val());
    }

    var valshort = parseInt($('#txtTwoRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtTwoRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txtTwoRupee_Short").val(0);
    $("#txtTwoRupee_Excess").val(0);
    $("#txtTwoRupee_TP").val(0);
    $("#txtTwoRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtTwoRupee_Short").val(valDeposite - valPhy)
        $("#txtTwoRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtTwoRupee_TP').val()) || 0;
        $("#txtTwoRupee_TA").val(Math.abs(rate * 2))
    }
    if (valDeposite <= valPhy) {
        $("#txtTwoRupee_Excess").val(valPhy - valDeposite)
        $("#txtTwoRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtTwoRupee_TP').val()) || 0;
        $("#txtTwoRupee_TA").val(Math.abs(rate * 2))
    }

    if ($('#txtTwoRupee_P').val() < var1010) {

        $("#txtTwoRupee_M").addClass("style111");
        $("#txtTwoRupee_CF").addClass("style111");


    }
    else {

        $("#txtTwoRupee_M").removeClass("style111");
        $("#txtTwoRupee_CF").removeClass("style111");

    }

    if ($('#txtTwoRupee_P').val() == '' || $('#txtTwoRupee_P').val() == 0) {
        $('#txtTwoRupee_M').attr('readonly', true);
        $('#txtTwoRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtTwoRupee_M').attr('readonly', false);
        $('#txtTwoRupee_CF').attr('readonly', false);
    }

}

function ValidateAmount1() {

   

    if ($('#txtOneRupee_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txtOneRupee_M").val());
    }
    if ($('#txtOneRupee_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txtOneRupee_CF").val());
    }

    if ($('#txtOneRupee_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txtOneRupee_P").val());
    }

    var var1010 = parseInt(vala + valb)

    if ($('#txtOneRupee').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txtOneRupee").val());
    }

    var valshort = parseInt($('#txtOneRupee_Short').val()) || 0;
    var valexcess = parseInt($('#txtOneRupee_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txtOneRupee_Short").val(0);
    $("#txtOneRupee_Excess").val(0);
    $("#txtOneRupee_TP").val(0);
    $("#txtOneRupee_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txtOneRupee_Short").val(valDeposite - valPhy)
        $("#txtOneRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtOneRupee_TP').val()) || 0;
        $("#txtOneRupee_TA").val(Math.abs(rate * 1))
    }
    if (valDeposite <= valPhy) {
        $("#txtOneRupee_Excess").val(valPhy - valDeposite)
        $("#txtOneRupee_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txtOneRupee_TP').val()) || 0;
        $("#txtOneRupee_TA").val(Math.abs(rate * 1))
    }

    if ($('#txtOneRupee_P').val() < var1010) {

        $("#txtOneRupee_M").addClass("style111");
        $("#txtOneRupee_CF").addClass("style111");


    }
    else {

        $("#txtOneRupee_M").removeClass("style111");
        $("#txtOneRupee_CF").removeClass("style111");

    }

    if ($('#txtOneRupee_P').val() == '' || $('#txtOneRupee_P').val() == 0) {
        $('#txtOneRupee_M').attr('readonly', true);
        $('#txtOneRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtOneRupee_M').attr('readonly', false);
        $('#txtOneRupee_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin20Rupee() {

   

    if ($('#txt20Coin_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt20Coin_M").val());
    }
    if ($('#txt20Coin_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt20Coin_CF").val());
    }

    if ($('#txt20Coin_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt20Coin_P").val());
    }

    var var1010 = parseInt(vala + valb)

    if ($('#txt20Coin').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt20Coin").val());
    }

    var valshort = parseInt($('#txt20Coin_Short').val()) || 0;
    var valexcess = parseInt($('#txt20Coin_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt20Coin_Short").val(0);
    $("#txt20Coin_Excess").val(0);
    $("#txt20Coin_TP").val(0);
    $("#txt20Coin_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt20Coin_Short").val(valDeposite - valPhy)
        $("#txt20Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt20Coin_TP').val()) || 0;
        $("#txt20Coin_TA").val(Math.abs(rate * 20))
    }
    if (valDeposite <= valPhy) {
        $("#txt20Coin_Excess").val(valPhy - valDeposite)
        $("#txt20Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt20Coin_TP').val()) || 0;
        $("#txt20Coin_TA").val(Math.abs(rate * 20))
    }

    if ($('#txt20Coin_P').val() < var1010) {

        $("#txt20Coin_M").addClass("style111");
        $("#txt20Coin_CF").addClass("style111");

    }
    else {

        $("#txt20Coin_M").removeClass("style111");
        $("#txt20Coin_CF").removeClass("style111");

    }

    if ($('#txt20Coin_P').val() == '' || $('#txt20Coin_P').val() == 0) {
        $('#txt20Coin_M').attr('readonly', true);
        $('#txt20Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt20Coin_M').attr('readonly', false);
        $('#txt20Coin_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin10() {

   

    if ($('#txt10Coin_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt10Coin_M").val());
    }
    if ($('#txt10Coin_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt10Coin_CF").val());
    }

    if ($('#txt10Coin_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt10Coin_P").val());
    }

    var var1010 = parseInt(vala + valb)

    if ($('#txt10Coin').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt10Coin").val());
    }

    var valshort = parseInt($('#txt10Coin_Short').val()) || 0;
    var valexcess = parseInt($('#txt10Coin_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt10Coin_Short").val(0);
    $("#txt10Coin_Excess").val(0);
    $("#txt10Coin_TP").val(0);
    $("#txt10Coin_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt10Coin_Short").val(valDeposite - valPhy)
        $("#txt10Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt10Coin_TP').val()) || 0;
        $("#txt10Coin_TA").val(Math.abs(rate * 10))
    }
    if (valDeposite <= valPhy) {
        $("#txt10Coin_Excess").val(valPhy - valDeposite)
        $("#txt10Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt10Coin_TP').val()) || 0;
        $("#txt10Coin_TA").val(Math.abs(rate * 10))
    }

    if ($('#txt10Coin_P').val() < var1010) {

        $("#txt10Coin_M").addClass("style111");
        $("#txt10Coin_CF").addClass("style111");

    }
    else {

        $("#txt10Coin_M").removeClass("style111");
        $("#txt10Coin_CF").removeClass("style111");

    }

    if ($('#txt10Coin_P').val() == '' || $('#txt10Coin_P').val() == 0) {
        $('#txt10Coin_M').attr('readonly', true);
        $('#txt10Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt10Coin_M').attr('readonly', false);
        $('#txt10Coin_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin5() {


   

    if ($('#txt5Coin_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt5Coin_M").val());
    }
    if ($('#txt5Coin_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt5Coin_CF").val());
    }

    if ($('#txt5Coin_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt5Coin_P").val());
    }

    var var1010 = parseInt(vala + valb)

    if ($('#txt5Coin').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt5Coin").val());
    }

    var valshort = parseInt($('#txt5Coin_Short').val()) || 0;
    var valexcess = parseInt($('#txt5Coin_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt5Coin_Short").val(0);
    $("#txt5Coin_Excess").val(0);
    $("#txt5Coin_TP").val(0);
    $("#txt5Coin_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt5Coin_Short").val(valDeposite - valPhy)
        $("#txt5Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt5Coin_TP').val()) || 0;
        $("#txt5Coin_TA").val(Math.abs(rate * 5))
    }
    if (valDeposite <= valPhy) {
        $("#txt5Coin_Excess").val(valPhy - valDeposite)
        $("#txt5Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt5Coin_TP').val()) || 0;
        $("#txt5Coin_TA").val(Math.abs(rate * 5))
    }


    if ($('#txt5Coin_P').val() < var1010) {

        $("#txt5Coin_M").addClass("style111");
        $("#txt5Coin_CF").addClass("style111");

    }
    else {

        $("#txt5Coin_M").removeClass("style111");
        $("#txt5Coin_CF").removeClass("style111");

    }

    if ($('#txt5Coin_P').val() == '' || $('#txt5Coin_P').val() == 0) {
        $('#txt5Coin_M').attr('readonly', true);
        $('#txt5Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt5Coin_M').attr('readonly', false);
        $('#txt5Coin_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin22() {


   

    if ($('#txt2Coin_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt2Coin_M").val());
    }
    if ($('#txt2Coin_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt2Coin_CF").val());
    }

    if ($('#txt2Coin_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt2Coin_P").val());
    }

    if ($('#txt2Coin').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt2Coin").val());
    }

    var valshort = parseInt($('#txt2Coin_Short').val()) || 0;
    var valexcess = parseInt($('#txt2Coin_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt2Coin_Short").val(0);
    $("#txt2Coin_Excess").val(0);
    $("#txt2Coin_TP").val(0);
    $("#txt2Coin_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt2Coin_Short").val(valDeposite - valPhy)
        $("#txt2Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt2Coin_TP').val()) || 0;
        $("#txt2Coin_TA").val(Math.abs(rate * 2))
    }
    if (valDeposite <= valPhy) {
        $("#txt2Coin_Excess").val(valPhy - valDeposite)
        $("#txt2Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt2Coin_TP').val()) || 0;
        $("#txt2Coin_TA").val(Math.abs(rate * 2))
    }


    if ($('#txt2Coin_P').val() < var1010) {

        $("#txt2Coin_M").addClass("style111");
        $("#txt2Coin_CF").addClass("style111");

    }
    else {

        $("#txt2Coin_M").removeClass("style111");
        $("#txt2Coin_CF").removeClass("style111");

    }

    if ($('#txt2Coin_P').val() == '' || $('#txt2Coin_P').val() == 0) {
        $('#txt2Coin_M').attr('readonly', true);
        $('#txt2Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt2Coin_M').attr('readonly', false);
        $('#txt2Coin_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin1() {



    if ($('#txt1Coin_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt1Coin_M").val());
    }
    if ($('#txt1Coin_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt1Coin_CF").val());
    }


    if ($('#txt1Coin_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt1Coin_P").val());
    }

    if ($('#txt1Coin').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt1Coin").val());
    }

    var valshort = parseInt($('#txt1Coin_Short').val()) || 0;
    var valexcess = parseInt($('#txt1Coin_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt1Coin_Short").val(0);
    $("#txt1Coin_Excess").val(0);
    $("#txt1Coin_TP").val(0);
    $("#txt1Coin_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt1Coin_Short").val(valDeposite - valPhy)
        $("#txt1Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt1Coin_TP').val()) || 0;
        $("#txt1Coin_TA").val(Math.abs(rate * 1))
    }
    if (valDeposite <= valPhy) {
        $("#txt1Coin_Excess").val(valPhy - valDeposite)
        $("#txt1Coin_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt1Coin_TP').val()) || 0;
        $("#txt1Coin_TA").val(Math.abs(rate * 1))
    }

    if ($('#txt1Coin_P').val() < var1010) {

        $("#txt1Coin_M").addClass("style111");
        $("#txt1Coin_CF").addClass("style111");

    }
    else {

        $("#txt1Coin_M").removeClass("style111");
        $("#txt1Coin_CF").removeClass("style111");

    }


    if ($('#txt1Coin_P').val() == '' || $('#txt1Coin_P').val() == 0) {
        $('#txt1Coin_M').attr('readonly', true);
        $('#txt1Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt1Coin_M').attr('readonly', false);
        $('#txt1Coin_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin50() {

    if ($('#txt50paisa_P').val() == '' || $('#txt50paisa_P').val() == 0) {
        $('#txt50paisa_M').attr('readonly', true);
        $('#txt50paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt50paisa_M').attr('readonly', false);
        $('#txt50paisa_CF').attr('readonly', false);
    }

    if ($('#txt50paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt50paisa_M").val());
    }
    if ($('#txt50paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt50paisa_CF").val());
    }

    if ($('#txt50paisa_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt50paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if ($('#txt50paisa').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt50paisa").val());
    }

    var valshort = parseInt($('#txt50paisa_Short').val()) || 0;
    var valexcess = parseInt($('#txt50paisa_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt50paisa_Short").val(0);
    $("#txt50paisa_Excess").val(0);
    $("#txt50paisa_TP").val(0);
    $("#txt50paisa_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt50paisa_Short").val(valDeposite - valPhy)
        $("#txt50paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt1Coin_TP').val()) || 0;
        $("#txt50paisa_TA").val(Math.abs(rate * 0.50))
    }
    if (valDeposite <= valPhy) {
        $("#txt50paisa_Excess").val(valPhy - valDeposite)
        $("#txt50paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt50paisa_TP').val()) || 0;
        $("#txt50paisa_TA").val(Math.abs(rate * 0.50))
    }

    if ($('#txt50paisa').val() < var1010) {

        $("#txt50paisa_M").addClass("style111");
        $("#txt50paisa_CF").addClass("style111");

    }
    else {

        $("#txt50paisa_M").removeClass("style111");
        $("#txt50paisa_CF").removeClass("style111");

    }

    if ($('#txt50paisa_P').val() == '' || $('#txt50paisa_P').val() == 0) {
        $('#txt50paisa_M').attr('readonly', true);
        $('#txt50paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt50paisa_M').attr('readonly', false);
        $('#txt50paisa_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin25() {


   

    if ($('#txt25paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt25paisa_M").val());
    }
    if ($('#txt25paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt25paisa_CF").val());
    }

    if ($('#txt25paisa_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt25paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if ($('#txt25paisa').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt25paisa").val());
    }

    var valshort = parseInt($('#txt25paisa_Short').val()) || 0;
    var valexcess = parseInt($('#txt25paisa_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt25paisa_Short").val(0);
    $("#txt25paisa_Excess").val(0);
    $("#txt25paisa_TP").val(0);
    $("#txt25paisa_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt25paisa_Short").val(valDeposite - valPhy)
        $("#txt25paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt25paisa_TP').val()) || 0;
        $("#txt25paisa_TA").val(Math.abs(rate * 0.25))
    }
    if (valDeposite <= valPhy) {
        $("#txt25paisa_Excess").val(valPhy - valDeposite)
        $("#txt25paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt25paisa_TP').val()) || 0;
        $("#txt25paisa_TA").val(Math.abs(rate * 0.25))
    }

    if ($('#txt25paisa_P').val() < var1010) {

        $("#txt25paisa_M").addClass("style111");
        $("#txt25paisa_CF").addClass("style111");

    }
    else {

        $("#txt25paisa_M").removeClass("style111");
        $("#txt25paisa_CF").removeClass("style111");

    }

    if ($('#txt25paisa_P').val() == '' || $('#txt25paisa_P').val() == 0) {
        $('#txt25paisa_M').attr('readonly', true);
        $('#txt25paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt25paisa_M').attr('readonly', false);
        $('#txt25paisa_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin20() {


   

    if ($('#txt20paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt20paisa_M").val());
    }
    if ($('#txt20paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt20paisa_CF").val());
    }

    if ($('#txt20paisa_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt20paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)
    if ($('#txt20paisa').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt20paisa").val());
    }
    var valshort = parseInt($('#txt20paisa_Short').val()) || 0;
    var valexcess = parseInt($('#txt20paisa_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt20paisa_Short").val(0);
    $("#txt20paisa_Excess").val(0);
    $("#txt20paisa_TP").val(0);
    $("#txt20paisa_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt20paisa_Short").val(valDeposite - valPhy)
        $("#txt20paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt20paisa_TP').val()) || 0;
        $("#txt20paisa_TA").val(Math.abs(rate * 0.20))
    }
    if (valDeposite <= valPhy) {
        $("#txt20paisa_Excess").val(valPhy - valDeposite)
        $("#txt20paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt20paisa_TP').val()) || 0;
        $("#txt20paisa_TA").val(Math.abs(rate * 0.20))
    }

    if ($('#txt20paisa_P').val() < var1010) {

        $("#txt20paisa_M").addClass("style111");
        $("#txt20paisa_CF").addClass("style111");

    }
    else {

        $("#txt20paisa_M").removeClass("style111");
        $("#txt20paisa_CF").removeClass("style111");

    }

    if ($('#txt20paisa_P').val() == '' || $('#txt20paisa_P').val() == 0) {
        $('#txt20paisa_M').attr('readonly', true);
        $('#txt20paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt20paisa_M').attr('readonly', false);
        $('#txt20paisa_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin10Paisa() {
   

    if ($('#txt10paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt10paisa_M").val());
    }
    if ($('#txt10paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt10paisa_CF").val());
    }

    if ($('#txt10paisa_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt10paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)

    if ($('#txt10paisa').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt10paisa").val());
    }
    var valshort = parseInt($('#txt10paisa_Short').val()) || 0;
    var valexcess = parseInt($('#txt10paisa_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt10paisa_Short").val(0);
    $("#txt10paisa_Excess").val(0);
    $("#txt10paisa_TP").val(0);
    $("#txt10paisa_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt10paisa_Short").val(valDeposite - valPhy)
        $("#txt10paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt10paisa_TP').val()) || 0;
        $("#txt10paisa_TA").val(Math.abs(rate * 0.10))
    }
    if (valDeposite <= valPhy) {
        $("#txt10paisa_Excess").val(valPhy - valDeposite)
        $("#txt10paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt10paisa_TP').val()) || 0;
        $("#txt10paisa_TA").val(Math.abs(rate * 0.10))
    }
    if ($('#txt10paisa').val() < var1010) {

        $("#txt10paisa_M").addClass("style111");
        $("#txt10paisa_CF").addClass("style111");

    }
    else {

        $("#txt10paisa_M").removeClass("style111");
        $("#txt10paisa_CF").removeClass("style111");

    }

    if ($('#txt10paisa_P').val() == '' || $('#txt10paisa_P').val() == 0) {
        $('#txt10paisa_M').attr('readonly', true);
        $('#txt10paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt10paisa_M').attr('readonly', false);
        $('#txt10paisa_CF').attr('readonly', false);
    }

}

function ValidateAmountCoin5Paisa() {


    if ($('#txt5paisa_P').val() == '' || $('#txt5paisa_P').val() == 0) {
        $('#txt5paisa_M').attr('readonly', true);
        $('#txt5paisa_CF').attr('readonly', true);
    }          
    else {     
        $('#txt5paisa_M').attr('readonly', false);
        $('#txt5paisa_CF').attr('readonly', false);
    }

    if ($('#txt5paisa_M').val() == '') {
        var vala = 0;
    }
    else {
        var vala = parseInt($("#txt5paisa_M").val());
    }
    if ($('#txt5paisa_CF').val() == '') {
        var valb = 0;
    }
    else {
        var valb = parseInt($("#txt5paisa_CF").val());
    }

    if ($('#txt5paisa_P').val() == '') {
        var valPhy = 0;
    }
    else {
        var valPhy = parseInt($("#txt5paisa_P").val());
    }

    var var1010 = parseInt(vala + valb)

    if ($('#txt5paisa').val() == '') {
        var valDeposite = 0;
    }
    else {
        var valDeposite = parseInt($("#txt5paisa").val());
    }
    var valshort = parseInt($('#txt5paisa_Short').val()) || 0;
    var valexcess = parseInt($('#txt5paisa_Excess').val()) || 0;
    var var1010 = parseInt(vala + valb)

    $("#txt5paisa_Short").val(0);
    $("#txt5paisa_Excess").val(0);
    $("#txt5paisa_TP").val(0);
    $("#txt5paisa_TA").val(0);

    if (valDeposite >= valPhy) {
        $("#txt5paisa_Short").val(valDeposite - valPhy)
        $("#txt5paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt5paisa_TP').val()) || 0;
        $("#txt5paisa_TA").val(Math.abs(rate * 0.10))
    }
    if (valDeposite <= valPhy) {
        $("#txt5paisa_Excess").val(valPhy - valDeposite)
        $("#txt5paisa_TP").val(Math.abs(valexcess - (valshort + var1010)))
        var rate = parseInt($('#txt5paisa_TP').val()) || 0;
        $("#txt5paisa_TA").val(Math.abs(rate * 0.10))
    }
    if ($('#txt5paisa_P').val() < var1010) {

        $("#txt5paisa_M").addClass("style111");
        $("#txt5paisa_CF").addClass("style111");

    }
    else {

        $("#txt5paisa_M").removeClass("style111");
        $("#txt5paisa_CF").removeClass("style111");

    }

}

function CalPhyamt() {

   
    if ($('#txtThousandRupee_P').val() == '') {
        var val1 = 0;
        
    }
    else {
        var val1 = parseInt($("#txtThousandRupee_P").val());
       
    }

    if ($('#txtFiveHundredRupee_P').val() == '') {
        var val2 = 0;
        
    }
    else {
        var val2 = parseInt($("#txtFiveHundredRupee_P").val());
       
    }

    if ($('#txtHundredRupee_P').val() == '') {
        var val3 = 0;
    }
    else {
        var val3 = parseInt($("#txtHundredRupee_P").val());
    }
    if ($('#txtFiftyRupee_P').val() == '') {
        var val4 = 0;
    }
    else {
        var val4 = parseInt($("#txtFiftyRupee_P").val());
    }
    if ($('#txtTwentyRupee_P').val() == '') {
        var val5 = 0;
    }
    else {
        var val5 = parseInt($("#txtTwentyRupee_P").val());
    }
    if ($('#txtTenRupee_P').val() == '') {
        var val6 = 0;
    }
    else {
        var val6 = parseInt($("#txtTenRupee_P").val());
    }
    if ($('#txtFiveRupee_P').val() == '') {
        var val7 = 0;
    }
    else {
        var val7 = parseInt($("#txtFiveRupee_P").val());
    }
    if ($('#txtTwoRupee_P').val() == '') {
        var val8 = 0;
    }
    else {
        var val8 = parseInt($("#txtTwoRupee_P").val());
    }
    if ($('#txtOneRupee_P').val() == '') {
        var val9 = 0;
    }
    else {
        var val9 = parseInt($("#txtOneRupee_P").val());
    }
    //--------------Coin---------------------------------------------------------------------------
    if ($('#txt20Coin_P').val() == '') {
        var val20 = 0;
    }
    else {
        var val20 = parseInt($("#txt20Coin_P").val());
    }
    if ($('#txt10Coin_P').val() == '') {
        var val10 = 0;
    }
    else {
        var val10 = parseInt($("#txt10Coin_P").val());
    }
    if ($('#txt5Coin_P').val() == '') {
        var val11 = 0;
    }
    else {
        var val11 = parseInt($("#txt5Coin_P").val());
    }
    if ($('#txt2Coin_P').val() == '') {
        var val12 = 0;
    }
    else {
        var val12 = parseInt($("#txt2Coin_P").val());
    }
    if ($('#txt1Coin_P').val() == '') {
        var val13 = 0;
    }
    else {
        var val13 = parseInt($("#txt1Coin_P").val());
    }
    if ($('#txt50paisa_P').val() == '') {
        var val14 = 0;
    }
    else {
        var val14 = parseInt($("#txt50paisa_P").val());
    }
    if ($('#txt25paisa_P').val() == '') {
        var val15 = 0;
    }
    else {
        var val15 = parseInt($("#txt25paisa_P").val());
    }

    if ($('#txt20paisa_P').val() == '') {
        var val16 = 0;
    }
    else {
        var val16 = parseInt($("#txt20paisa_P").val());
    }
    if ($('#txt10paisa_P').val() == '') {
        var val17 = 0;
    }
    else {
        var val17 = parseInt($("#txt10paisa_P").val());
    }
    if ($('#txt5paisa_P').val() == '') {
        var val18 = 0;
    }
    else {
        var val18 = parseInt($("#txt5paisa_P").val());
    }
    if ($('#txtTwoThousandRupee_P').val() == '') {
        var val19 = 0;
    }
    else {
        var val19 = parseInt($("#txtTwoThousandRupee_P").val());
    }

    CalPhyNotes();
    CalPhyCoin();
    calphydepamount();



    $("#txtTotal_P").val(val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8 + val9 + val10 + val11 + val12 + val13 + val14 + val15 + val16 + val17 + val18 + val19 + val20);
   
    if ($('#txtTwoThousandRupee_P').val() == '' || $('#txtTwoThousandRupee_P').val() == 0) {
        $('#txtTwoThousandRupee_M').attr('readonly', true);
        $('#txtTwoThousandRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtTwoThousandRupee_M').attr('readonly', false);
        $('#txtTwoThousandRupee_CF').attr('readonly', false);
    }

    if ($('#txtThousandRupee_P').val() == '' || $('#txtThousandRupee_P').val() == 0) {
        $('#txtThousandRupee_M').attr('readonly', true);
        $('#txtThousandRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtThousandRupee_M').attr('readonly', false);
        $('#txtThousandRupee_CF').attr('readonly', false);
    }

    if ($('#txtFiveHundredRupee_P').val() == '' || $('#txtFiveHundredRupee_P').val() == 0) {
        $('#txtFiveHundradeRupee_M').attr('readonly', true);
        $('#txtFiveHundradeRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtFiveHundradeRupee_M').attr('readonly', false);
        $('#txtFiveHundradeRupee_CF').attr('readonly', false);
    }

    if ($('#txtHundradeRupee_P').val() == '' || $('#txtHundradeRupee_P').val() == 0) {
        $('#txtHundradeRupee_M').attr('readonly', true);
        $('#txtHundradeRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtHundradeRupee_M').attr('readonly', false);
        $('#txtHundradeRupee_CF').attr('readonly', false);
    }
    if ($('#txtFiftyRupee_P').val() == '' || $('#txtFiftyRupee_P').val() == 0) {
        $('#txtFiftyRupee_M').attr('readonly', true);
        $('#txtFiftyRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtFiftyRupee_M').attr('readonly', false);
        $('#txtFiftyRupee_CF').attr('readonly', false);
    }
    if ($('#txtTwentyRupee_P').val() == '' || $('#txtTwentyRupee_P').val() == 0) {
        $('#txtTwentyRupee_M').attr('readonly', true);
        $('#txtTwentyRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtTwentyRupee_M').attr('readonly', false);
        $('#txtTwentyRupee_CF').attr('readonly', false);
    }
    if ($('#txtTenRupee_P').val() == '' || $('#txtTenRupee_P').val() == 0) {
        $('#txtTenRupee_M').attr('readonly', true);
        $('#txtTenRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtTenRupee_M').attr('readonly', false);
        $('#txtTenRupee_CF').attr('readonly', false);
    }
    if ($('#txtFiveRupee_P').val() == '' || $('#txtFiveRupee_P').val() == 0) {
        $('#txtFiveRupee_M').attr('readonly', true);
        $('#txtFiveRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtFiveRupee_M').attr('readonly', false);
        $('#txtFiveRupee_CF').attr('readonly', false);
    }
    if ($('#txtTwoRupee_P').val() == '' || $('#txtTwoRupee_P').val() == 0) {
        $('#txtTwoRupee_M').attr('readonly', true);
        $('#txtTwoRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtTwoRupee_M').attr('readonly', false);
        $('#txtTwoRupee_CF').attr('readonly', false);
    }
    if ($('#txtOneRupee_P').val() == '' || $('#txtOneRupee_P').val() == 0) {
        $('#txtOneRupee_M').attr('readonly', true);
        $('#txtOneRupee_CF').attr('readonly', true);
    }
    else {
        $('#txtOneRupee_M').attr('readonly', false);
        $('#txtOneRupee_CF').attr('readonly', false);
    }
    if ($('#txt20Coin_P').val() == '' || $('#txt20Coin_P').val() == 0) {
        $('#txt20Coin_M').attr('readonly', true);
        $('#txt20Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt20Coin_M').attr('readonly', false);
        $('#txt20Coin_CF').attr('readonly', false);
    }
    if ($('#txt10Coin_P').val() == '' || $('#txt10Coin_P').val() == 0) {
        $('#txt10Coin_M').attr('readonly', true);
        $('#txt10Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt10Coin_M').attr('readonly', false);
        $('#txt10Coin_CF').attr('readonly', false);
    }
    if ($('#txt5Coin_P').val() == '' || $('#txt5Coin_P').val() == 0) {
        $('#txt5Coin_M').attr('readonly', true);
        $('#txt5Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt5Coin_M').attr('readonly', false);
        $('#txt5Coin_CF').attr('readonly', false);
    }
    if ($('#txt2Coin_P').val() == '' || $('#txt2Coin_P').val() == 0) {
        $('#txt2Coin_M').attr('readonly', true);
        $('#txt2Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt2Coin_M').attr('readonly', false);
        $('#txt2Coin_CF').attr('readonly', false);
    }
    if ($('#txt1Coin_P').val() == '' || $('#txt1Coin_P').val() == 0) {
        $('#txt1Coin_M').attr('readonly', true);
        $('#txt1Coin_CF').attr('readonly', true);
    }
    else {
        $('#txt1Coin_M').attr('readonly', false);
        $('#txt1Coin_CF').attr('readonly', false);
    }
    if ($('#txt50paisa_P').val() == '' || $('#txt50paisa_P').val() == 0) {
        $('#txt50paisa_M').attr('readonly', true);
        $('#txt50paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt50paisa_M').attr('readonly', false);
        $('#txt50paisa_CF').attr('readonly', false);
    }
    if ($('#txt25paisa_P').val() == '' || $('#txt25paisa_P').val() == 0) {
        $('#txt25paisa_M').attr('readonly', true);
        $('#txt25paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt25paisa_M').attr('readonly', false);
        $('#txt25paisa_CF').attr('readonly', false);
    }
    if ($('#txt20paisa_P').val() == '' || $('#txt20paisa_P').val() == 0) {
        $('#txt20paisa_M').attr('readonly', true);
        $('#txt20paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt20paisa_M').attr('readonly', false);
        $('#txt20paisa_CF').attr('readonly', false);
    }
    if ($('#txt10paisa_P').val() == '' || $('#txt10paisa_P').val() == 0) {
        $('#txt10paisa_M').attr('readonly', true);
        $('#txt10paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt10paisa_M').attr('readonly', false);
        $('#txt10paisa_CF').attr('readonly', false);
    }
    if ($('#txt5paisa_P').val() == '' || $('#txt5paisa_P').val() == 0) {
        $('#txt5paisa_M').attr('readonly', true);
        $('#txt5paisa_CF').attr('readonly', true);
    }
    else {
        $('#txt5paisa_M').attr('readonly', false);
        $('#txt5paisa_CF').attr('readonly', false);
    }

}

function CalPhyNotes() {

    if ($('#txtThousandRupee_P').val() == '') {
        var val1 = 0;
    }
    else {
        var val1 = parseInt($("#txtThousandRupee_P").val());
    }
    if ($('#txtFiveHundredRupee_P').val() == '') {
        var val2 = 0;
    }
    else {
        var val2 = parseInt($("#txtFiveHundredRupee_P").val());
    }
    if ($('#txtHundredRupee_P').val() == '') {
        var val3 = 0;
    }
    else {
        var val3 = parseInt($("#txtHundredRupee_P").val());
    }
    if ($('#txtFiftyRupee_P').val() == '') {
        var val4 = 0;
    }
    else {
        var val4 = parseInt($("#txtFiftyRupee_P").val());
    }
    if ($('#txtTwentyRupee_P').val() == '') {
        var val5 = 0;
    }
    else {
        var val5 = parseInt($("#txtTwentyRupee_P").val());
    }
    if ($('#txtTenRupee_P').val() == '') {
        var val6 = 0;
    }
    else {
        var val6 = parseInt($("#txtTenRupee_P").val());
    }
    if ($('#txtFiveRupee_P').val() == '') {
        var val7 = 0;
    }
    else {
        var val7 = parseInt($("#txtFiveRupee_P").val());
    }
    if ($('#txtTwoRupee_P').val() == '') {
        var val8 = 0;
    }
    else {
        var val8 = parseInt($("#txtTwoRupee_P").val());
    }
    if ($('#txtOneRupee_P').val() == '') {
        var val9 = 0;
    }
    else {
        var val9 = parseInt($("#txtOneRupee_P").val());
    }
    if ($('#txtTwoThousandRupee_P').val() == '') {
        var val10 = 0;
    }
    else {
        var val10 = parseInt($("#txtTwoThousandRupee_P").val());
    }

    $("#lblTotalNotes").val(val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8 + val9 + val10);

}

function calphydepamount() {


    var val1 = parseInt($("#txtThousandRupee").val());
    var val2 = parseInt($("#txtFiveHundredRupee").val());
    var val3 = parseInt($("#txtHundredRupee").val());
    var val4 = parseInt($("#txtFiftyRupee").val());
    var val5 = parseInt($("#txtTwentyRupee").val());
    var val6 = parseInt($("#txtTenRupee").val());
    var val7 = parseInt($("#txtFiveRupee").val());
    var val8 = parseInt($("#txtTwoRupee").val());
    var val9 = parseInt($("#txtOneRupee").val());
    var val10 = parseInt($("#txt10Coin").val());
    var val11 = parseInt($("#txt5Coin").val());
    var val12 = parseInt($("#txt2Coin").val());
    var val13 = parseInt($("#txt1Coin").val());
    var val19 = parseInt($("#txtTwoThousandRupee").val());
    var val20 = parseInt($("#txt20Coin").val());
    //var val14 = parseInt($("#txt50paisa").val());
    //var val15 = parseInt($("#txt25paisa").val());
    //var val16 = parseInt($("#txt20paisa").val());
    //var val17 = parseInt($("#txt10paisa").val());
    //var val18 = parseInt($("#txt5paisa").val());
   // + val14 * 0.5 + val15 * 0.25 + val16 * 0.2 + val17 * 0.1 + val18 * 0.05
   
    

    $("#lblDepAmt").val(val1 * 200 + val2 * 500 + val3 * 100 + val4 * 50 + val5 * 20 + val6 * 10 + val7 * 5 + val8 * 2
                        + val9 * 1 + val10 * 10 + val11 * 5 + val12 * 2 + val13 * 1  + val19 * 2000 + val20 * 20);
}

function CalPhyCoin() {
    if ($('#txt20Coin_P').val() == '') {
        var val19 = 0;
    }
    else {
        var val19 = parseInt($("#txt20Coin_P").val());
    }
    if ($('#txt10Coin_P').val() == '') {
        var val10 = 0;
    }
    else {
        var val10 = parseInt($("#txt10Coin_P").val());
    }
    if ($('#txt5Coin_P').val() == '') {
        var val11 = 0;
    }
    else {
        var val11 = parseInt($("#txt5Coin_P").val());
    }
    if ($('#txt2Coin_P').val() == '') {
        var val12 = 0;
    }
    else {
        var val12 = parseInt($("#txt2Coin_P").val());
    }
    if ($('#txt1Coin_P').val() == '') {
        var val13 = 0;
    }
    else {
        var val13 = parseInt($("#txt1Coin_P").val());
    }
    if ($('#txt50paisa_P').val() == '') {
        var val14 = 0;
    }
    else {
        var val14 = parseInt($("#txt50paisa_P").val());
    }
    if ($('#txt25paisa_P').val() == '') {
        var val15 = 0;
    }
    else {
        var val15 = parseInt($("#txt25paisa_P").val());
    }

    if ($('#txt20paisa_P').val() == '') {
        var val16 = 0;
    }
    else {
        var val16 = parseInt($("#txt20paisa_P").val());
    }
    if ($('#txt10paisa_P').val() == '') {
        var val17 = 0;
    }
    else {
        var val17 = parseInt($("#txt10paisa_P").val());
    }
    if ($('#txt5paisa_P').val() == '') {
        var val18 = 0;
    }
    else {
        var val18 = parseInt($("#txt5paisa_P").val());
    }





    $("#lblTotalCoins").val(val10 + val11 + val12 + val13 + val14 + val15 + val16 + val17 + val18 + val19);

}

function Cal_M() {

    debugger;

    if ($('#txtThousandRupee_M').val() == '') {
        var val1 = 0;
    }
    else {
        var val1 = parseInt($("#txtThousandRupee_M").val());
    }
    if ($('#txtFiveHundradeRupee_M').val() == '') {
        var val2 = 0;
    }
    else {
        var val2 = parseInt($("#txtFiveHundradeRupee_M").val());
    }
    if ($('#txtHundredRupee_M').val() == '') {
        var val3 = 0;
    }
    else {
        var val3 = parseInt($("#txtHundredRupee_M").val());
    }
    if ($('#txtFiftyRupee_M').val() == '') {
        var val4 = 0;
    }
    else {
        var val4 = parseInt($("#txtFiftyRupee_M").val());
    }
    if ($('#txtTwentyRupee_M').val() == '') {
        var val5 = 0;
    }
    else {
        var val5 = parseInt($("#txtTwentyRupee_M").val());
    }
    if ($('#txtTenRupee_M').val() == '') {
        var val6 = 0;
    }
    else {
        var val6 = parseInt($("#txtTenRupee_M").val());
    }
    if ($('#txtFiveRupee_M').val() == '') {
        var val7 = 0;
    }
    else {
        var val7 = parseInt($("#txtFiveRupee_M").val());
    }
    if ($('#txtTwoRupee_M').val() == '') {
        var val8 = 0;
    }
    else {
        var val8 = parseInt($("#txtTwoRupee_M").val());
    }
    if ($('#txtOneRupee_M').val() == '') {
        var val9 = 0;
    }
    else {
        var val9 = parseInt($("#txtOneRupee_M").val());
    }
    //--------------Coin---------------------------------------------------------------------------
    if ($('#txt20Coin_M').val() == '') {
        var val20 = 0;
    }
    else {
        var val20 = parseInt($("#txt20Coin_M").val());
    }
    if ($('#txt10Coin_M').val() == '') {
        var val10 = 0;
    }
    else {
        var val10 = parseInt($("#txt10Coin_M").val());
    }
    if ($('#txt5Coin_M').val() == '') {
        var val11 = 0;
    }
    else {
        var val11 = parseInt($("#txt5Coin_M").val());
    }
    if ($('#txt2Coin_M').val() == '') {
        var val12 = 0;
    }
    else {
        var val12 = parseInt($("#txt2Coin_M").val());
    }
    if ($('#txt1Coin_M').val() == '') {
        var val13 = 0;
    }
    else {
        var val13 = parseInt($("#txt1Coin_M").val());
    }
    if ($('#txt50paisa_M').val() == '') {
        var val14 = 0;
    }
    else {
        var val14 = parseInt($("#txt50paisa_M").val());
    }
    if ($('#txt25paisa_M').val() == '') {
        var val15 = 0;
    }
    else {
        var val15 = parseInt($("#txt25paisa_M").val());
    }

    if ($('#txt20paisa_M').val() == '') {
        var val16 = 0;
    }
    else {
        var val16 = parseInt($("#txt20paisa_M").val());
    }
    if ($('#txt10paisa_M').val() == '') {
        var val17 = 0;
    }
    else {
        var val17 = parseInt($("#txt10paisa_M").val());
    }
    if ($('#txt5paisa_M').val() == '') {
        var val18 = 0;
    }
    else {
        var val18 = parseInt($("#txt5paisa_M").val());
    }
    if ($('#txtTwoThousandRupee_M').val() == '') {
        var val19 = 0;
    }
    else {
        var val19 = parseInt($("#txtTwoThousandRupee_M").val());
    }

    $("#txtTotal_M").val(val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8 + val9 + val10 + val11 + val12 + val13 + val14 + val15 + val16 + val17 + val18 + val19 + val20);

}

function Cal_CF() {

    debugger;
    if ($('#txtThousandRupee_CF').val() == '') {
        var val1 = 0;
    }
    else {
        var val1 = parseInt($("#txtThousandRupee_CF").val());
    }
    if ($('#txtFiveHundradeRupee_CF').val() == '') {
        var val2 = 0;
    }
    else {
        var val2 = parseInt($("#txtFiveHundradeRupee_CF").val());
    }
    if ($('#txtHundredRupee_CF').val() == '') {
        var val3 = 0;
    }
    else {
        var val3 = parseInt($("#txtHundredRupee_CF").val());
    }
    if ($('#txtFiftyRupee_CF').val() == '') {
        var val4 = 0;
    }
    else {
        var val4 = parseInt($("#txtFiftyRupee_CF").val());
    }
    if ($('#txtTwentyRupee_CF').val() == '') {
        var val5 = 0;
    }
    else {
        var val5 = parseInt($("#txtTwentyRupee_CF").val());
    }
    if ($('#txtTenRupee_CF').val() == '') {
        var val6 = 0;
    }
    else {
        var val6 = parseInt($("#txtTenRupee_CF").val());
    }
    if ($('#txtFiveRupee_CF').val() == '') {
        var val7 = 0;
    }
    else {
        var val7 = parseInt($("#txtFiveRupee_CF").val());
    }
    if ($('#txtTwoRupee_CF').val() == '') {
        var val8 = 0;
    }
    else {
        var val8 = parseInt($("#txtTwoRupee_CF").val());
    }
    if ($('#txtOneRupee_CF').val() == '') {
        var val9 = 0;
    }
    else {
        var val9 = parseInt($("#txtOneRupee_CF").val());
    }
    //--------------Coin---------------------------------------------------------------------------
    if ($('#txt20Coin_CF').val() == '') {
        var val20 = 0;
    }
    else {
        var val20 = parseInt($("#txt20Coin_CF").val());
    }
    if ($('#txt10Coin_CF').val() == '') {
        var val10 = 0;
    }
    else {
        var val10 = parseInt($("#txt10Coin_CF").val());
    }
    if ($('#txt5Coin_CF').val() == '') {
        var val11 = 0;
    }
    else {
        var val11 = parseInt($("#txt5Coin_CF").val());
    }
    if ($('#txt2Coin_CF').val() == '') {
        var val12 = 0;
    }
    else {
        var val12 = parseInt($("#txt2Coin_CF").val());
    }
    if ($('#txt1Coin_CF').val() == '') {
        var val13 = 0;
    }
    else {
        var val13 = parseInt($("#txt1Coin_CF").val());
    }
    if ($('#txt50paisa_CF').val() == '') {
        var val14 = 0;
    }
    else {
        var val14 = parseInt($("#txt50paisa_CF").val());
    }
    if ($('#txt25paisa_CF').val() == '') {
        var val15 = 0;
    }
    else {
        var val15 = parseInt($("#txt25paisa_CF").val());
    }

    if ($('#txt20paisa_CF').val() == '') {
        var val16 = 0;
    }
    else {
        var val16 = parseInt($("#txt20paisa_CF").val());
    }
    if ($('#txt10paisa_CF').val() == '') {
        var val17 = 0;
    }
    else {
        var val17 = parseInt($("#txt10paisa_CF").val());
    }
    if ($('#txt5paisa_CF').val() == '') {
        var val18 = 0;
    }
    else {
        var val18 = parseInt($("#txt5paisa_CF").val());
    }

    if ($('#txtTwoThousandRupee_CF').val() == '') {
        var val19 = 0;
    }
    else {
        var val19 = parseInt($("#txtTwoThousandRupee_CF").val());
    }



    $("#txtTotal_CF").val(val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8 + val9 + val10 + val11 + val12 + val13 + val14 + val15 + val16 + val17 + val18 + val19 + val20);

}

function Cal_Short() {

    if ($('#txtThousandRupee_Short').val() == '') {
        var val1 = 0;
    }
    else {
        var val1 = parseInt($("#txtThousandRupee_Short").val());
    }
    if ($('#txtFiveHundradeRupee_Short').val() == '') {
        var val2 = 0;
    }
    else {
        var val2 = parseInt($("#txtFiveHundradeRupee_Short").val());
    }
    if ($('#txtHundredRupee_Short').val() == '') {
        var val3 = 0;
    }
    else {
        var val3 = parseInt($("#txtHundredRupee_Short").val());
    }
    if ($('#txtFiftyRupee_Short').val() == '') {
        var val4 = 0;
    }
    else {
        var val4 = parseInt($("#txtFiftyRupee_Short").val());
    }
    if ($('#txtTwentyRupee_Short').val() == '') {
        var val5 = 0;
    }
    else {
        var val5 = parseInt($("#txtTwentyRupee_Short").val());
    }
    if ($('#txtTenRupee_Short').val() == '') {
        var val6 = 0;
    }
    else {
        var val6 = parseInt($("#txtTenRupee_Short").val());
    }
    if ($('#txtFiveRupee_Short').val() == '') {
        var val7 = 0;
    }
    else {
        var val7 = parseInt($("#txtFiveRupee_Short").val());
    }
    if ($('#txtTwoRupee_Short').val() == '') {
        var val8 = 0;
    }
    else {
        var val8 = parseInt($("#txtTwoRupee_Short").val());
    }
    if ($('#txtOneRupee_Short').val() == '') {
        var val9 = 0;
    }
    else {
        var val9 = parseInt($("#txtOneRupee_Short").val());
    }
    //--------------Coin---------------------------------------------------------------------------

    if ($('#txt20Coin_Short').val() == '') {
        var val20 = 0;
    }
    else {
        var val20 = parseInt($("#txt20Coin_Short").val());
    }
    if ($('#txt10Coin_Short').val() == '') {
        var val10 = 0;
    }
    else {
        var val10 = parseInt($("#txt10Coin_Short").val());
    }
    if ($('#txt5Coin_Short').val() == '') {
        var val11 = 0;
    }
    else {
        var val11 = parseInt($("#txt5Coin_Short").val());
    }
    if ($('#txt2Coin_Short').val() == '') {
        var val12 = 0;
    }
    else {
        var val12 = parseInt($("#txt2Coin_Short").val());
    }
    if ($('#txt1Coin_Short').val() == '') {
        var val13 = 0;
    }
    else {
        var val13 = parseInt($("#txt1Coin_Short").val());
    }
    if ($('#txt50paisa_Short').val() == '') {
        var val14 = 0;
    }
    else {
        var val14 = parseInt($("#txt50paisa_Short").val());
    }
    if ($('#txt25paisa_Short').val() == '') {
        var val15 = 0;
    }
    else {
        var val15 = parseInt($("#txt25paisa_Short").val());
    }

    if ($('#txt20paisa_Short').val() == '') {
        var val16 = 0;
    }
    else {
        var val16 = parseInt($("#txt20paisa_Short").val());
    }
    if ($('#txt10paisa_Short').val() == '') {
        var val17 = 0;
    }
    else {
        var val17 = parseInt($("#txt10paisa_Short").val());
    }
    if ($('#txt5paisa_Short').val() == '') {
        var val18 = 0;
    }
    else {
        var val18 = parseInt($("#txt5paisa_Short").val());
    }

    if ($('#txtTwoThousandRupee_Short').val() == '') {
        var val19 = 0;
    }
    else {
        var val19 = parseInt($("#txtTwoThousandRupee_Short").val());
    }
    $("#txtTotal_Short").val(val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8 + val9 + val10 + val11 + val12 + val13 + val14 + val15 + val16 + val17 + val18 + val19 + val20);

}

function Cal_Excess() {

    if ($('#txtThousandRupee_Excess').val() == '') {
        var val1 = 0;
    }
    else {
        var val1 = parseInt($("#txtThousandRupee_Excess").val());
    }
    if ($('#txtFiveHundradeRupee_Excess').val() == '') {
        var val2 = 0;
    }
    else {
        var val2 = parseInt($("#txtFiveHundradeRupee_Excess").val());
    }
    if ($('#txtHundredRupee_Excess').val() == '') {
        var val3 = 0;
    }
    else {
        var val3 = parseInt($("#txtHundredRupee_Excess").val());
    }
    if ($('#txtFiftyRupee_Excess').val() == '') {
        var val4 = 0;
    }
    else {
        var val4 = parseInt($("#txtFiftyRupee_Excess").val());
    }
    if ($('#txtTwentyRupee_Excess').val() == '') {
        var val5 = 0;
    }
    else {
        var val5 = parseInt($("#txtTwentyRupee_Excess").val());
    }
    if ($('#txtTenRupee_Excess').val() == '') {
        var val6 = 0;
    }
    else {
        var val6 = parseInt($("#txtTenRupee_Excess").val());
    }
    if ($('#txtFiveRupee_Excess').val() == '') {
        var val7 = 0;
    }
    else {
        var val7 = parseInt($("#txtFiveRupee_Excess").val());
    }
    if ($('#txtTwoRupee_Excess').val() == '') {
        var val8 = 0;
    }
    else {
        var val8 = parseInt($("#txtTwoRupee_Excess").val());
    }
    if ($('#txtOneRupee_Excess').val() == '') {
        var val9 = 0;
    }
    else {
        var val9 = parseInt($("#txtOneRupee_Excess").val());
    }
    //--------------Coin---------------------------------------------------------------------------
    if ($('#txt20Coin_Excess').val() == '') {
        var val20 = 0;
    }
    else {
        var val20 = parseInt($("#txt20Coin_Excess").val());
    }
    if ($('#txt10Coin_Excess').val() == '') {
        var val10 = 0;
    }
    else {
        var val10 = parseInt($("#txt10Coin_Excess").val());
    }
    if ($('#txt5Coin_Excess').val() == '') {
        var val11 = 0;
    }
    else {
        var val11 = parseInt($("#txt5Coin_Excess").val());
    }
    if ($('#txt2Coin_Excess').val() == '') {
        var val12 = 0;
    }
    else {
        var val12 = parseInt($("#txt2Coin_Excess").val());
    }
    if ($('#txt1Coin_Excess').val() == '') {
        var val13 = 0;
    }
    else {
        var val13 = parseInt($("#txt1Coin_Excess").val());
    }
    if ($('#txt50paisa_Excess').val() == '') {
        var val14 = 0;
    }
    else {
        var val14 = parseInt($("#txt50paisa_Excess").val());
    }
    if ($('#txt25paisa_Excess').val() == '') {
        var val15 = 0;
    }
    else {
        var val15 = parseInt($("#txt25paisa_Excess").val());
    }

    if ($('#txt20paisa_Excess').val() == '') {
        var val16 = 0;
    }
    else {
        var val16 = parseInt($("#txt20paisa_Excess").val());
    }
    if ($('#txt10paisa_Excess').val() == '') {
        var val17 = 0;
    }
    else {
        var val17 = parseInt($("#txt10paisa_Excess").val());
    }
    if ($('#txt5paisa_Excess').val() == '') {
        var val18 = 0;
    }
    else {
        var val18 = parseInt($("#txt5paisa_Excess").val());
    }

    if ($('#txtTwoThousandRupee_Excess').val() == '') {
        var val19 = 0;
    }
    else {
        var val19 = parseInt($("#txtTwoThousandRupee_Excess").val());
    }

    $("#txtTotal_Excess").val(val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8 + val9 + val10 + val11 + val12 + val13 + val14 + val15 + val16 + val17 + val18 + val19 + val20);

}

function Cal_TP() {

    debugger;

    if ($('#txtTwoThousandRupee_TP').val() == '') {
        var val1 = 0;
    }
    else {
        var val1 = parseInt($("#txtTwoThousandRupee_TP").val())
        val11000 = (val1 * 2000);
    }
    if ($('#txtThousandRupee_TP').val() == '') {
        var val2 = 0;
    }
    else {
        var val2 = parseInt($("#txtThousandRupee_TP").val())
        val22 = (val2 * 200);
    }
    if ($('#txtFiveHundradeRupee_TP').val() == '') {
        var val3 = 0;
    }
    else {
        var val3 = parseInt($("#txtFiveHundradeRupee_TP").val())
        val33 = (val3 * 500);
    }
    if ($('#txtHundredRupee_TP').val() == '') {
        var val4 = 0;
    }
    else {
        var val4 = parseInt($("#txtHundredRupee_TP").val())
        val44 = (val4 * 100);
    }
    if ($('#txtFiftyRupee_TP').val() == '') {
        var val5 = 0;
    }
    else {
        var val5 = parseInt($("#txtFiftyRupee_TP").val())
        val55 = (val5 * 50);

    }
    if ($('#txtTwentyRupee_TP').val() == '') {
        var val6 = 0;
    }
    else {
        var val6 = parseInt($("#txtTwentyRupee_TP").val())
        val66 = (val6 * 20);
    }
    if ($('#txtTenRupee_TP').val() == '') {
        var val7 = 0;
    }
    else {
        var val7 = parseInt($("#txtTenRupee_TP").val())
        val77 = (val7 * 10);

    }
    if ($('#txtFiveRupee_TP').val() == '') {
        var val8 = 0;
    }
    else {
        var val8 = parseInt($("#txtFiveRupee_TP").val())
        val88 = (val8 * 5);
    }

    if ($('#txtTwoRupee_TP').val() == '') {
        var val99 = 0;
    }
    else {
        var val99 = parseInt($("#txtTwoRupee_TP").val());
        val9999 = (val99 * 2);
    }

    if ($('#txtOneRupee_TP').val() == '') {
        var val9 = 0;
    }
    else {
        var val9 = parseInt($("#txtOneRupee_TP").val());
        val999 = (val9 * 1);

    }
    //--------------Coin---------------------------------------------------------------------------

    if ($('#txt20Coin_TP').val() == '') {
        var val20_rupee = 0;
    }
    else {
        var val20_rupee = parseInt($("#txt20Coin_TP").val())
        var val20_rupee_1 = (val20_rupee * 20);
    }
    if ($('#txt10Coin_TP').val() == '') {
        var val10 = 0;
    }
    else {
        var val10 = parseInt($("#txt10Coin_TP").val())
        val100 = (val10 * 10);

    }


    if ($('#txt5Coin_TP').val() == '') {
        var val11 = 0;
    }
    else {
        var val11 = parseInt($("#txt5Coin_TP").val())
        var val111 = (val11 * 5);
    }


    if ($('#txt2Coin_TP').val() == '') {
        var val12 = 0;
    }
    else {
        var val12 = parseInt($("#txt2Coin_TP").val());
        var val122 = (val12 * 2);

    }


    if ($('#txt1Coin_TP').val() == '') {
        var val13 = 0;
    }
    else {
        var val13 = parseInt($("#txt1Coin_TP").val());
        var val133 = (val13 * 1);


    }
    if ($('#txt50paisa_TP').val() == '') {
        var val14 = 0;
    }
    else {
        var val14 = parseInt($("#txt50paisa_TP").val());
        var val144 = (val14 * 0.50);
    }

    if ($('#txt25paisa_TP').val() == '') {
        var val15 = 0;
    }
    else {
        var val15 = parseInt($("#txt25paisa_TP").val())
        var val155 = (val15 * 0.25);
    }


    if ($('#txt20paisa_TP').val() == '') {
        var val16 = 0;
    }
    else {
        var val16 = parseInt($("#txt20paisa_TP").val())
        var val166 = (val16 * 0.20);

    }
    if ($('#txt10paisa_TP').val() == '') {
        var val17 = 0;
    }
    else {
        var val17 = parseInt($("#txt10paisa_TP").val());
        var val177 = (val17 * 0.10);
    }

    if ($('#txt5paisa_TP').val() == '') {
        var val18 = 0;
    }
    else {
        var val18 = parseInt($("#txt5paisa_TP").val());
        var val188 = (val18 * 0.05);
    }


    $("#txtTotalDiffAmount").val(val11000 + val22 + val33 + val44 + val55 + val66 + val77 + val88 + val999 + val9999 + val100 + val111 + val122 + val133 + val144 + val155 + val166 + val177 + val188 + val20_rupee_1);
    $("#txtTotalDiffpcs").val(val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8 + val9 + val99 + val10 + val11 + val12 + val13 + val14 + val15 + val16 + val17 + val18 + val20_rupee);
    $("#txtDiscamt").val(val11000 + val22 + val33 + val44 + val55 + val66 + val77 + val88 + val999 + val9999 + val100 + val111 + val122 + val133 + val144 + val155 + val166 + val177 + val188 + val20_rupee_1);
    $("#txtDiscpcs").val(val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8 + val9 + val99 + val10 + val11 + val12 + val13 + val14 + val15 + val16 + val17 + val18 + val20_rupee);

}

function Cal_TotalAmount() {


    debugger;

    if ($('#txtThousandRupee').val() == '') {
        var val1 = 0;
    }
    else {
        var val1 = parseInt($("#txtThousandRupee").val());
    }
    if ($('#txtFiveHundredRupee').val() == '') {
        var val2 = 0;
    }
    else {
        var val2 = parseInt($("#txtFiveHundredRupee").val());
    }
    if ($('#txtHundredRupee').val() == '') {
        var val3 = 0;
    }
    else {
        var val3 = parseInt($("#txtHundredRupee").val());
    }
    if ($('#txtFiftyRupee').val() == '') {
        var val4 = 0;
    }
    else {
        var val4 = parseInt($("#txtFiftyRupee").val());
    }
    if ($('#txtTwentyRupee').val() == '') {
        var val5 = 0;
    }
    else {
        var val5 = parseInt($("#txtTwentyRupee").val());
    }
    if ($('#txtTenRupee').val() == '') {
        var val6 = 0;
    }
    else {
        var val6 = parseInt($("#txtTenRupee").val());
    }
    if ($('#txtFiveRupee').val() == '') {
        var val7 = 0;
    }
    else {
        var val7 = parseInt($("#txtFiveRupee").val());
    }
    if ($('#txtTwoRupee').val() == '') {
        var val8 = 0;
    }
    else {
        var val8 = parseInt($("#txtTwoRupee").val());
    }
    if ($('#txtOneRupee').val() == '') {
        var val9 = 0;
    }
    else {
        var val9 = parseInt($("#txtOneRupee").val());
    }
    //--------------Coin---------------------------------------------------------------------------
    if ($('#txt20Coin').val() == '') {
        var val20 = 0;
    }
    else {
        var val20 = parseInt($("#txt20Coin").val());
    }
    if ($('#txt10Coin').val() == '') {
        var val10 = 0;
    }
    else {
        var val10 = parseInt($("#txt10Coin").val());
    }
    if ($('#txt5Coin').val() == '') {
        var val11 = 0;
    }
    else {
        var val11 = parseInt($("#txt5Coin").val());
    }
    if ($('#txt2Coin').val() == '') {
        var val12 = 0;
    }
    else {
        var val12 = parseInt($("#txt2Coin").val());
    }
    if ($('#txt1Coin').val() == '') {
        var val13 = 0;
    }
    else {
        var val13 = parseInt($("#txt1Coin").val());
    }
    if ($('#txt50paisa').val() == '') {
        var val14 = 0;
    }
    else {
        var val14 = parseInt($("#txt50paisa").val());
    }
    if ($('#txt25paisa').val() == '') {
        var val15 = 0;
    }
    else {
        var val15 = parseInt($("#txt25paisa").val());
    }

    if ($('#txt20paisa').val() == '') {
        var val16 = 0;
    }
    else {
        var val16 = parseInt($("#txt20paisa").val());
    }
    if ($('#txt10paisa').val() == '') {
        var val17 = 0;
    }
    else {
        var val17 = parseInt($("#txt10paisa").val());
    }
    if ($('#txt5paisa').val() == '') {
        var val18 = 0;
    }
    else {
        var val18 = parseInt($("#txt5paisa").val());
    }

    if ($('#txtTwoThousandRupee').val() == '') {
        var val19 = 0;
    }
    else {
        var val19 = parseInt($("#txtTwoThousandRupee").val());
    }
    $("#txtTotalAmt").val(val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8 + val9 + val10 + val11 + val12 + val13 + val14 + val15 + val16 + val17 + val18 + val19 + val20);

}

$(function () {
    
    $("#datepicker").datepicker({ dateFormat: 'dd/mm/yy' });
});

$(function () {
    $("#timepicker").timepicker();
});

function load() {
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(jsFunctions);

   
}

function ToggleHeader() {

    $('#SearhHeader').hide(); 


}

$(function () {


    $('#<%=txtDtPickup.ClientID %>').datepicker({
        dateFormat: "dd/mm/yy",
        showOn: "button",
        buttonImage: "../Images/calendar.png",
        buttonImageOnly: true

    });

});


$(function () {
    $('#<%=txtDepSlipNo.ClientID %>').keypress(function (e) {
        if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

            return false;
        }
    });
});


$(function () {
    $('#<%=txtScrachCardNo.ClientID %>').keypress(function (e) {
        if (e.which != 0 && (e.which < 48 || e.which > 57)) {

            return false;
        }
    });
});
$(function () {
    $('#<%=txtSealNo.ClientID %>').keypress(function (e) {
        if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

            return false;
        }
    });
});
$(function () {
    $('#<%=txtpickupAmount.ClientID %>').keypress(function (e) {
        if (e.which != 46 && e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {

            return false;
        }
    });
});





