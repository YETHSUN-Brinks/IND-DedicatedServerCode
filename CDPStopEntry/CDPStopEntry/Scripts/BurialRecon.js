
var cdpSiteURL, delay;
var activeAjaxConnections = 0;
var isFirstTimeLoad = true;
$(function () {
    setTimeout(CheckAjax, 100);
    setTimeout(DoNotCall, 100);
    delay = 500;
});
function DoNotCall() {
    isFirstTimeLoad: false;
}
function CheckAjax() {
    if (activeAjaxConnections === 0) {
        $(".loaderGIF").delay(2000).hide();
    }
    else {
        $(".loaderGIF").delay(2000).show();
    }
    setTimeout(CheckAjax, 150);
}

var errorAjax = "Plese Contact Admin";
$(document).ready(function () {
    cdpSiteURL = $("#hdnCDPSiteURL").val();
});

function getBurialBankAccount() {
    var bankid = $('#ddlDepositBankEntry option:selected').val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/BurialRecon/getDepositAccount',
        data: '{burialbankid:"' + bankid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var acList = results;
            $("#ddlDepositAccount").empty();
            if (acList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlDepositAccount").append(options1);
                for (var a = 0; a < acList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + acList[a].burialaccountid + '>' + acList[a].accountname + '</option>';
                    $("#ddlDepositAccount").append(bill1);
                }
            }
            else {
                $("#ddlDepositAccount").empty();
                var options01 = "<option value='0'>--Select--</option>";
                $("#ddlDepositAccount").append(options01);
            }
            activeAjaxConnections--;
        },
        failure: function (response) {
            activeAjaxConnections--;
            swal({
                title: failureAjax,
                type: "Error"
            });
        },
        error: function (xhr) {
            activeAjaxConnections--;
            swal({
                title: errorAjax,
                type: "Error"
            });
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}


//Search BGSJob Data
function SearchDepositDate_Data() {

    $("#tbodyDepositHeader").empty();
    var bindCit = "";
    bindCit += '<tr><th title=""><span id="spanBranch"></span></th><th><span id="spanDateOfPickup"><i></i></span></th></tr>';

    $("#tbodyDepositHeader").append(bindCit);

    var depositeBranch = $('#ddlDepositBranch option:selected').text();
    var depositeDate = $("#txtDepositDate").val();
    $("#spanBranch").text(branchName);
    $("#spanDateOfPickup").text(pickupDate);
    var branchid = $('#ddlDepositeBranch option:selected').val();
    if (branchid === "" || branchid === null) {
        swal("Empty Field", "Please Select Branch", "error");
        return false;
    }
    if (depositeDate === "" || depositeDate === null) {
        swal("Empty Field", "Please Select Deposit date", "error");
        return false;
    }
    var deposit = {};
    deposit.branchid = branchid;
    deposit.billtocustomerid = depositdate;

    $.ajax({
        type: "POST",
        url: '' + cdpSiteURL + '/BurialRecon/SearchDepositDataEntry',
        data: '{deposit: ' + JSON.stringify(deposit) + '}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var result = JSON.parse(response);
            var depositList = result.depositList;
            if (depositList.length !== 0) {
                $("#tbodyDepositDetails").empty();
                for (var r = 0; r < depositList.length; r++) {
                    var bind12 = "";
                    bind12 += '<tr><td>' + depositList[r].discripency + '</td><td>' + depositList[r].date + '</td><td>' + depositList[r].branch + '</td><td>' + depositList[r].bankName + '</td>';
                    bind12 += '<td>' + depositList[r].accountNo + '</td><td>' + depositList[r].depSlip + '</td><td>' + depositList[r].depositAmt + '</td><td>' + depositList[r].discripencyAmt + '</td><td>' + depositList[r].actualDepositAmt + '</td></tr>';
                    $("#tbodyDepositDetails").append(bind12);
                }
            }
            else {
                $("#tbodyDepositeDetails").empty();
                var emptyRoute = '<tr> <td colspan="9" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                $("#tbodyDepositDetails").append(emptyRoute);
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}
