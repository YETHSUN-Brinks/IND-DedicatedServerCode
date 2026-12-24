//genearate GUID Jquery //09-03-2018
function generateguid() {
    function s4() {
        return Math.floor((1 + Math.random()) * 0x10000)
            .toString(16)
            .substring(1);
    }
    return s4() + s4() + '-' + s4() + '-' + s4() + '-' + s4() + '-' + s4() + s4() + s4();
}

function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 31 && (charCode < 48 || charCode > 57))
        return false;

    return true;
}
function formatJSONdate(str) {
    var num = parseInt(str.replace(/[^0-9]/g, ""));
    var date = new Date(num);
    var formatted = ("0" + date.getDate()).slice(-2) + "-" + ("0" + (date.getMonth() + 1)).slice(-2) + "-" + date.getFullYear();
    //+ " " + ("0" + date.getHours()).slice(-2) + ":" + ("0" + date.getMinutes()).slice(-2) + ":" + date.getSeconds();
    return formatted;
}


function formatJSONdateTime(str) {
    var num = parseInt(str.replace(/[^0-9]/g, ""));
    var date = new Date(num);
    var formatted = ("0" + date.getDate()).slice(-2) + "-" + ("0" + (date.getMonth() + 1)).slice(-2) + "-" + date.getFullYear()
        + " " +
        ("0" + date.getHours()).slice(-2) + ":" + ("0" + date.getMinutes()).slice(-2); //+ ":" + date.getSeconds();
    //handleSingleDigit(handleHours(date.getHours())) + ":" + handleSingleDigit(date.getMinutes()) + ":" + handleSingleDigit(date.getSeconds()) + " " + (date.getHours() < 12 ? "AM" : "PM");
    return formatted;
}

function convertISTDateTime(str) {
    //var date = new Date(str),
    //    mnth = ("0" + (date.getMonth() + 1)).slice(-2),
    //    day = ("0" + date.getDate()).slice(-2);
    //return [day, mnth, date.getFullYear()].join("-");
    var date = new Date(str);
    var formatted = ("0" + date.getDate()).slice(-2) + "-" + ("0" + (date.getMonth() + 1)).slice(-2) + "-" + date.getFullYear()
        + " " +
        ("0" + date.getHours()).slice(-2) + ":" + ("0" + date.getMinutes()).slice(-2); //+ ":" + date.getSeconds();
        //handleSingleDigit(handleHours(date.getHours())) + ":" + handleSingleDigit(date.getMinutes()) + ":" + handleSingleDigit(date.getSeconds()) + " " + (date.getHours() < 12 ? "AM" : "PM");
    return formatted;
}
function convertISTDate(str) {
    //var date = new Date(str),
    //    mnth = ("0" + (date.getMonth() + 1)).slice(-2),
    //    day = ("0" + date.getDate()).slice(-2);
    //return [day, mnth, date.getFullYear()].join("-");
    var date = new Date(str);
    var formatted = ("0" + date.getDate()).slice(-2) + "-" + ("0" + (date.getMonth() + 1)).slice(-2) + "-" + date.getFullYear();
        //+ " " + ("0" + date.getHours()).slice(-2) + ":" + ("0" + date.getMinutes()).slice(-2) + ":" + date.getSeconds();
    return formatted;
}
// Prepends 0 to a single digit number.
function handleSingleDigit(num) {
    return ((num.toString().length === 1) ? "0" + num : num);
}

// Accepts an hour 0-23, returns 1-12
function handleHours(hours) {
    hours = (hours > 12 ? hours - 12 : hours);
    if (hours.toString() === "0") hours = "12";
    return hours;
}

function convertISTDateToDateTime(str) {
    var date = new Date(str),
        mnth = ("0" + (date.getMonth() + 1)).slice(-2),
        day = ("0" + date.getDate()).slice(-2);
    var formatedDate = day + "-" + mnth + "-" + date.getFullYear() + " " +
        handleSingleDigit(handleHours(date.getHours())) + ":"   + handleSingleDigit(date.getMinutes()) + ":" + handleSingleDigit(date.getSeconds()) + " "
        + (date.getHours() < 12 ? "AM" : "PM");
    return formatedDate;
}


function ConvertJsonDateString(jsonDate) {
    var shortDate = null;
    if (jsonDate) {
        var regex = /-?\d+/;
        var matches = regex.exec(jsonDate);
        var dt = new Date(parseInt(matches[0]));
        var month = dt.getMonth() + 1;
        var monthString = month > 9 ? month : '0' + month;
        var day = dt.getDate();
        var dayString = day > 9 ? day : '0' + day;
        var year = dt.getFullYear();
        shortDate = dayString + '-' + monthString + '-' + year;
    }
    return shortDate;
};


$(document).ready(function () {
    $(".TotalRequestCount_Tab").kendoTabStrip({
        animation: {
            open: {
                effects: "fadeIn"
            }
        }
    });
    //$(document).on('click', '.relasecount_id', function () {
    //$('.TotalRequestCount_Tab .relasecount_id').click(function () {
    //    debugger;
    //    //showPageLoadingSpinner();
    //    var id = "14";
    //    //var Re_url = '@Url.Action("ReleaseOrder", "Delivery",new { @id="14"})';
    //    var Re_url = "/Delivery/ReleaseOrder/" + id;
    //    window.location.href = Re_url;
    //});

    //$('.TotalRequestCount_Tab .shipcount_id').click(function () {

    //    var Re_url = '/Shipment/ShipmentCreation/3';
    //    window.location.href = Re_url;
    //});

    //$('.TotalRequestCount_Tab .deliverycount_id').click(function () {
        
    //    var Re_url = '/Delivery/DeliveryIndex/20';
    //    window.location.href = Re_url;
    //});
});