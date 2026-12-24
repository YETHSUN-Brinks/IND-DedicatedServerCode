/// Priyanka code
function onHAWBdataBound() {
    //this.expandRow(this.tbody.find("tr.k-master-row").first());
    $("#CommodityGrd .k-grid-edit").removeClass("k-button k-button-icontext").addClass("k-grid-edit");
    $("#CommodityGrd .k-grid-delete").removeClass("k-button k-button-icontext").addClass("k-grid-delete");
}
function checkDupsConsignee() {
    debugger
    var dirty = false;
    $(function () {
        $(document).ready(function () {
            debugger
            var currentPart = null;
            var ligrid = $("#CommodityGrd").data("kendoGrid");
            var lidata = ligrid.dataSource.data();
            $.each(lidata, function (i, row) {
                debugger
                var part = row.consignee_customer_Guid;

                //the row has been edited set the part number
                if (this.dirty == true) {
                    currentPart = this.consignee_customer_Guid;
                }

                //check the part number against rows that have not been edited
                if (this.dirty == false) {

                    // if un-edited row part number matches edited rows part number return true
                    if ($.trim(row.consignee_customer_Guid) == currentPart) {
                        dirty = true;
                    }
                }
            });

        });

    });
    return dirty;
}

function onHAWBCancel() {
    //this.expandRow(this.tbody.find("tr.k-master-row").first());
    $("#CommodityGrd .k-grid-edit").removeClass("k-button k-button-icontext").addClass("k-grid-edit");
    $("#CommodityGrd .k-grid-delete").removeClass("k-button k-button-icontext").addClass("k-grid-delete");
    this.cancelChanges();
}
function onSaveHAW(e) {
    debugger
    if (checkDupsConsignee() == true) {

        e.preventDefault();
        alert("Consignee name should not be Same.")
        //reset the change back to original
        // packingListGrid.dataSource.read();
        //do not save changes by return false
        return false;
    }

}
function onGridEdit(e) {
    debugger;
    $("#CommodityGrd .k-grid-update").removeClass("k-button k-button-icontext k-primary");
    $("#CommodityGrd .k-grid-cancel").removeClass("k-button k-button-icontext");
    debugger
    var hawbid = generateguid();
    //generateguid();
    var shipmentid = $("#shipmentid").val();
    var modetransfer = $("#SelectedModeTransfers").val();
    var MAWBNo = $("#txtmawabno").val();
    var scheduledate = $("#scheduledate").val();
    var Exedate = $("#ExeDate").val();
    //var shipmentType = "Consolidated";
    var shipperid = $("#hdnshipperGuid").val();
    var originesite = $("#hdnpickupsitecode").val();
    var commodityId = $("#ddlcommoditygrp").val();
    var commodityTypeId = $("#ddlcommodityTypegrp").val()[0];
    var CommdityName = $("#ddlcommodityTypegrp option:selected").text();
    var shipperName = $("#txtRequester").val();
    var consigneeid = $("#hdnconsignee").val();
    var consigneeName = $("#txtconsignee_customer_id").val();// $("#Pikker").text();
    var netweightTypeId = $("#ddlNetunit").val();
    var grossweightTypeId = $("#ddlunit").val();
    var noofpackages = $("#txtNoOFPackages").val();
    var contentqty = $("#txtqty").val();
    var netweight = $("#txtnetwt").val();
    var grossweight = $("#txtgrosswt").val();
    $("#HAWB_shipmentid").val(shipmentid);
    $("#ShipmentType").text(shipmentType);
    $("#MAWB").text(MAWBNo);
    $("#shipperName").text(shipperName);
    $("#ConsigneeName").text(consigneeName);
    var HAWBGrid = $("#CommodityGrd").data("kendoGrid");
    var shipmentType = $("input[name = 'Selectedshipmentype']:checked").attr("text");


    var data = HAWBGrid.dataSource.at(0);
    data.fields["commoditygroup_Guid"].editable = true;
    //var multi = $("#ddlcommodityTypegrp").data("kendoMultiSelect");
    //            var multiDataItems = multi.dataItems();
    //            var selectedProducts = [];
    //          //  console.log(multiDataItems);
    //            for (var i = 0; i < multiDataItems.length; i += 1) {
    //                var currentProduct = multiDataItems[i];

    //                selectedProducts.push({
    //                    CommodityID: currentProduct.guid,
    //                    CommodityName: currentProduct.description
    //                })
    //            }
    //   console.log(selectedProducts);

    if (e.model.isNew() && !e.model.dirty) {
        debugger

        var data = HAWBGrid.dataSource.at(0);
        //  data.fields["commoditygroup_Guid"].editable = true;
        // data.fields["CommdityName"].editable = true;
        //data.fields["consignee_customer_Guid"].editable = true;
        //data.fields["hawbno"].editable = true;
        //data.fields["noofpackages"].editable = true;
        //data.fields["contentqty"].editable = true;
        //data.fields["netweight"].editable = true;
        //data.fields["netweight_UOM_Guid"].editable = true;
        //data.fields["grossweight"].editable = true;
        //data.fields["grossweight_UOM_Guid"].editable = true;

        $('#commoditygroup_Guid').attr("Disabled", true);
        $("#CommdityName").attr("readonly", true)

        e.model.set("commoditygroup_Guid", commodityId); // set commodity value           
        e.model.set("consignee_customer_Guid", consigneeid);
        e.model.set("hawbno", MAWBNo);
        e.model.set("noofpackages", noofpackages);
        e.model.set("contentqty", contentqty);
        e.model.set("netweight", netweight);
        e.model.set("netweight_UOM_Guid", netweightTypeId);
        e.model.set("grossweight", grossweight);
        e.model.set("grossweight_UOM_Guid", grossweightTypeId);
        e.model.set("CommdityName", CommdityName);
        e.model.set("hawbid", hawbid);
        e.model.set("action", "New");
        e.model.set("commodity_Guid", commodityTypeId);

        // data.fields["commoditygroup_Guid"].editable = false;
        // data.fields["CommdityName"].editable = false;
        //data.fields["consignee_customer_Guid"].editable = true;
        //data.fields["hawbno"].editable = true;
        //data.fields["noofpackages"].editable = true;
        //data.fields["contentqty"].editable = true;
        //data.fields["netweight"].editable = true;
        //data.fields["netweight_UOM_Guid"].editable = true;
        //data.fields["grossweight"].editable = true;
        //  data.fields["grossweight_UOM_Guid"].editable = true;

    }
    if (e.model.Status == "") {
        e.model.set("Status", "NEW")
    }
    else {
        e.model.set("Status", "UPDATE")
    }
    if (e.model.hawbid == 0) {
        e.model.set("EditStatus", "new")
    }
    else {
        e.model.set("EditStatus", "modify")
    }

    var data = e.model;
    if (shipmentType === "Direct") {
        // $("#CommodityGrd .k-grid-delete").hide();
        HAWBGrid.closeCell();
        e.preventDefault();
    }
    else {
        debugger
        //  $("#CommodityGrd .k-grid-delete").show();
        var data = HAWBGrid.dataSource.at(0);
        // $("#commoditygroup_Guid").attr("readonly", true)
        //var dropdownlist = $("commoditygroup_Guid").data("kendoDropDownList");
        // dropdownlist.enable(false);

        //$('#commoditygroup_Guid').attr("readonly", true); 
        $("#CommdityName").attr("readonly", true)
        //data.fields["commoditygroup_Guid"].editable = false;
        // data.fields["CommdityName"].editable = false;


    }
}
$(document).ready(function () {
    /*code by rupali*/
    $("#btHAWB_Next").click(function () {
        var parent_fieldset = $(this).parents('.s1');
        var next_step1 = true;
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        //rupali code added 22-03-2018
        $("#lblshipperName").text($("#txtRequester").val());
        $("#lblconsigneeName").text($("#txtconsignee_customer_id").val());
        $("#lblMAWB").text($("#txtmawabno").val());
        //ended code

        //check if HAWB details grid have record or not
        debugger
        var HAWID;
        var HAWBGrid = $("#CommodityGrd").data("kendoGrid");
        var gridData = HAWBGrid.dataSource.data();
        if (gridData.length == 0) {
            next_step1 = false;
            //if not then alert msg to add at least one record
            alert("enter at least one record.");

        }
        //on next button passed HAWB model to action by ajax
        //passed data to action to save
        else {
            debugger
            var shipmentid = $("#shipmentid").val();
            var lstObj = [];
            for (var i = 0; i < gridData.length; i++) {
                var obj = {
                    //hawbid: $("#HAWB_shipmentid").val(),
                    hawbid: gridData[i].hawbid,
                    //shipmentid_Guid: gridData[i].shipmentid_Guid,
                    shipmentid_Guid: shipmentid,
                    consignee_customer_Guid: gridData[i].consignee_customer_Guid,
                    hawbno: gridData[i].hawbno,
                    commoditygroup_Guid: gridData[i].commoditygroup_Guid,
                    commodity_Guid: gridData[i].commodity_Guid,
                    // commodity_Guid: 'c5d1ccf3-27df-4d97-807c-7aac0b25b732',
                    netweight: gridData[i].netweight,
                    netweight_UOM_Guid: gridData[i].netweight_UOM_Guid,
                    grossweight: gridData[i].grossweight,
                    grossweight_UOM_Guid: gridData[i].grossweight_UOM_Guid,
                    noofpackages: gridData[i].noofpackages,
                    contentqty: gridData[i].contentqty,
                    action: gridData[i].action,
                    CommdityName: gridData[i].CommdityName,
                    Status: gridData[i].Status
                };
                lstObj.push(obj);
                HAWID = gridData[i].hawbid;

            }

            debugger
            $.ajax({

                url: './Insert_HAWBDetails',//'@Url.Action("Insert_HAWBDetails", "Shipment")',
                type: "POST",
                data: { objHAWB: lstObj, shipperid: shipmentid, HAWID: HAWID },
                dataType: "json",
                success: function (response) {
                    debugger;
                    if (response.length > 0) {
                        //var HAWBGrid = $("#CommodityGrd").data("kendoGrid");
                        var data = response[0];
                        // console.log(data);
                        //  HAWBGrid.dataSource.data(data);
                        var lstdata = [];
                        for (var i = 0; i < response.length; i++) {
                            var objdata = {
                                hawbid: response[i].hawbid,
                                shipmentid_Guid: response[i].shipmentid_Guid,
                                commoditygroup_Guid: response[i].commoditygroup_Guid,
                                CommdityName: response[i].CommdityName,
                                commodity_Guid: response[i].commodity_Guid,
                                consignee_customer_Guid: response[i].consignee_customer_Guid,
                                hawbno: response[i].hawbno,
                                noofpackages: response[i].noofpackages,
                                contentqty: response[i].contentqty,
                                netweight: response[i].netweight,
                                netweight_UOM_Guid: response[i].netweight_UOM_Guid,
                                grossweight: response[i].grossweight,
                                grossweight_UOM_Guid: response[i].grossweight_UOM_Guid,
                                action: response[i].action,
                                Status: response[i].Status
                            };
                            lstdata.push(objdata);
                        }
                        HAWBGrid.dataSource.data(lstdata);
                        $("#HAWBID").val(response[0].hawbid)
                        //  alert($("#HAWBID").val())
                        next_step1 = true;

                        if (next_step1) {
                            debugger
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


                },
                error: function (response) {
                    next_step1 = true;
                    // alert(response.responseText);
                    //next_step1 = false;
                }

            })


        }
    });
});
    //End priyanks code