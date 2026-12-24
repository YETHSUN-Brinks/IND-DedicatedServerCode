//develop by rupali 01-03-2018
function onPackingGridEdit(e) {
    debugger
    //this.expandRow(this.tbody.find("tr.k-master-row").first());
    $("#grdpackinglist .k-grid-update").removeClass("k-button k-button-icontext k-primary");
    $("#grdpackinglist .k-grid-cancel").removeClass("k-button k-button-icontext");

    //change the statusid to identifiy the row isNew or edit after insert in db
    if (e.model.dbStatus == "") {
        e.model.set("statusid", 1)
        e.model.set("action", "NEW")
    }
    else if (e.model.dbStatus == "inserted") {
        e.model.set("statusid", 1)
        e.model.set("action", "UPDATE")
    }

}
function ondataBound() {
    //this.expandRow(this.tbody.find("tr.k-master-row").first());
    $("#grdpackinglist .k-grid-edit").removeClass("k-button k-button-icontext").addClass("k-grid-edit");
    $("#grdpackinglist .k-grid-delete").removeClass("k-button k-button-icontext").addClass("k-grid-delete");
}
function onCancel() {
    //this.expandRow(this.tbody.find("tr.k-master-row").first());
    $("#grdpackinglist .k-grid-edit").removeClass("k-button k-button-icontext").addClass("k-grid-edit");
    $("#grdpackinglist .k-grid-delete").removeClass("k-button k-button-icontext").addClass("k-grid-delete");
    this.cancelChanges();
}

function onSave(e) {
    debugger

    var packingListGrid = $("#grdpackinglist").data("kendoGrid");
    var data = packingListGrid.dataSource.data();
    if (e.model.packinglistid === "") {
        e.model.packinglistid = generateguid()
    }
    if (checkDups() == true) {

        e.preventDefault();
        alert("This bar number already exists, please update that bar number!");
        //reset the change back to original
        // packingListGrid.dataSource.read();
        //do not save changes by return false
        return false;
    }
    else {
        $(".k-grid-save-changes").show();
    }
}

//genearate GUID Jquery //09-03-2018
function generateguid() {
    function s4() {
        return Math.floor((1 + Math.random()) * 0x10000)
            .toString(16)
            .substring(1);
    }
    return s4() + s4() + '-' + s4() + '-' + s4() + '-' + s4() + '-' + s4() + s4() + s4();
}

function checkDups() {
    debugger
    var dirty = false;
    $(function () {
        $(document).ready(function () {
            debugger
            var currentPart = null;
            var ligrid = $("#grdpackinglist").data("kendoGrid");
            var lidata = ligrid.dataSource.data();
            $.each(lidata, function (i, row) {
                debugger
                var part = row.barno;

                //the row has been edited set the part number
                if (this.dirty == true) {
                    currentPart = this.barno;
                }

                //check the part number against rows that have not been edited
                if (this.dirty == false) {

                    // if un-edited row part number matches edited rows part number return true
                    if ($.trim(row.barno) == currentPart) {
                        dirty = true;
                    }
                }
            });

        });

    });
    return dirty;
}

function AddData() {

    var packingList = [];
    debugger
    var Brand = $("#txtBrand").val();
    var BoxMarks = $("#txtBoxMarks").val();
    var fromBarNo = $("#txtfromBarNo").val();
    var ToBarNo = $("#txtToBarNo").val();
    var weight = $("#txtweight").val();
    var fineness = $("#txtfineness").val();
    //perform save
    if (Brand != null && BoxMarks != null && fromBarNo != null && ToBarNo != null && weight != 0 && fineness != null) {
        //insert range wise Barlist in packinglist
        for (i = fromBarNo; i <= ToBarNo; i++) {

            var list = {
                packinglistid: generateguid(),
                brand: Brand,
                boxmark: BoxMarks,
                barno: i,
                weight: weight,
                fineness: fineness,
                statusid: 0,
                action: "NEW"
            };
            packingList.push(list);
        }
        //bind EXISITNG packinglist data TO LIST
        var packingListGrid = $("#grdpackinglist").data("kendoGrid");

        if (packingListGrid.dataSource.data().length !== 0) {
            for (i = 0; i <= packingListGrid.dataSource.data().length - 1; i++) {

                var list1 = {
                    packinglistid: packingListGrid.dataSource.data()[i].packinglistid,
                    brand: packingListGrid.dataSource.data()[i].brand,
                    boxmark: packingListGrid.dataSource.data()[i].boxmark,
                    barno: packingListGrid.dataSource.data()[i].barno,
                    weight: packingListGrid.dataSource.data()[i].weight,
                    fineness: packingListGrid.dataSource.data()[i].fineness,
                    statusid: packingListGrid.dataSource.data()[i].statusid,
                    action: packingListGrid.dataSource.data()[i].action
                };
                packingList.push(list1);
            }
        }
        //  $scope.packingList.push(packingListGrid.dataSource.data());

        packingListGrid.dataSource.data([]);
        //packingListGrid.dataSource.read();
        // packingListGrid.dataSource.data().push.apply(, $scope.packingList)
        packingListGrid.dataSource.data(packingList);

        packingList.length = 0;
        //clear textbox
        ClearModel();
    }
}
function ClearModel() {
    $("#txtBrand").val('');
    $("#txtBoxMarks").val('');
    $("#txtfromBarNo").val('');
    $("#txtToBarNo").val('');
    $("#txtweight").val('');
    $("#txtfineness").val('');
}
$(document).ready(function () {
    //register custom validation rules
    (function ($, kendo) {
        $.extend(true, kendo.ui.validator, {
            rules: { // custom rules
                productnamevalidation: function (input, params) {
                    if (input.is("[name='BarNo']") && input.val() == "") {
                        input.attr("data-productnamevalidation-msg", "Bar No is required");
                        // return /^[A-Z]/.test(input.val());
                        return false;
                    }
                    if (input.is("[name='Brand']") && input.val() == "") {
                        input.attr("data-productnamevalidation-msg", "Brand is required");
                        return false;
                    }
                    if (input.is("[name='BoxMarks']") && input.val() == "") {
                        input.attr("data-productnamevalidation-msg", "Box Marks is required");
                        return false;
                    }
                    if (input.is("[name='Weight']") && input.val() != "") {
                        input.attr("data-productnamevalidation-msg", "Weight is required");
                        return /^(0|[1-9]\d*)(\.\d+)?$/.test(input.val());
                    }
                    if (input.is("[name='Fineness']") && input.val() == "") {
                        input.attr("data-productnamevalidation-msg", "Fineness is required");
                        return false;
                    }
                    return true;
                }
            },
            messages: { //custom rules messages
                productnamevalidation: function (input) {
                    // return the message text
                    return input.attr("data-val-productnamevalidation");
                }
            }
        });
    })(jQuery, kendo);

    $("#btnPackingList_Next").click(function () {
        debugger
        var packingList = [];
        var shipmentid = $("#shipmentid").val();
        var hawbid = $("#HAWBID").val();
        var next_step1 = true;
        var parent_fieldset = $(this).parents('.s1');
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');
        //bind packinglist data to kendo grid
        var packingListGrid = $("#grdpackinglist").data("kendoGrid");

        //if (packingListGrid.dataSource.data().length != 0)
        //    $scope.packingList.push(packingListGrid.dataSource.data());
        ispackingListAvailable = $("#CONODNotifications").val()

        if (ispackingListAvailable && packingListGrid.dataSource.data().length === 0) {
            alert("Please insert packingList");
        }
        if (packingListGrid.dataSource.data().length !== 0) {
            debugger
            for (i = 0; i <= packingListGrid.dataSource.data().length - 1; i++) {
                var list = {
                    packinglistid: packingListGrid.dataSource.data()[i].packinglistid,
                    hawbid_Guid: hawbid,//'123e4567-e89b-12d3-a456-426655440000',
                    shipmentid_Guid: shipmentid,
                    barno: packingListGrid.dataSource.data()[i].barno,
                    weight: packingListGrid.dataSource.data()[i].weight,
                    brand: packingListGrid.dataSource.data()[i].brand,
                    boxmark: packingListGrid.dataSource.data()[i].boxmark,
                    fineness: packingListGrid.dataSource.data()[i].fineness,
                    statusid: packingListGrid.dataSource.data()[i].statusid,
                    action: packingListGrid.dataSource.data()[i].action
                };
                packingList.push(list);
            }
            $.ajax({
                url: './Insert_packingListDetails',//'@Url.Action("Insert_packingListDetails", "Shipment")',
                type: "POST",
                data: { obj: packingList },
                dataType: "json",
                success: function (response) {
                    //bind packinglist
                    //  var data = JSON.parse(response);
                    next_step1 = true;
                    packingListGrid.dataSource.data(response);
                    if (next_step1) {
                        alert("Save Successfully");
                        parent_fieldset.fadeOut(400, function () {
                            debugger
                            // change icons
                            current_active_step.removeClass('active').addClass('activated').next().addClass('active');
                            // progress bar
                            bar_progress(progress_line, 'right');
                            // show next step
                            $(this).next().fadeIn();
                            // scroll window to beginning of the form
                            scroll_to_class($('.f1'), 20);
                        });
                    }
                },
                error: function (response) {
                    alert("Contact To Admin");
                    next_step1 = false;
                }

            });
        }
        else {
            if (next_step1) {
                parent_fieldset.fadeOut(400, function () {
                    debugger
                    // change icons
                    current_active_step.removeClass('active').addClass('activated').next().addClass('active');
                    // progress bar
                    bar_progress(progress_line, 'right');
                    // show next step
                    $(this).next().fadeIn();
                    // scroll window to beginning of the form
                    scroll_to_class($('.f1'), 20);
                });
            }
        }
    });
});