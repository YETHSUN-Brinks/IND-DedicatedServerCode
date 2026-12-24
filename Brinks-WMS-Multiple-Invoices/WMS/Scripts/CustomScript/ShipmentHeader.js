
function Cascadingdropdown() {
    debugger;
    var commoditygroup_Guid = $("#ddlcommoditygrp").val();

    $.ajax({
        url: "./GetNEWCascadCommodityGroup",//"@Url.Action('GetNEWCascadCommodityGroup', 'Shipment')",
        type: "POST",
        data: { commoditygroup_Guid: commoditygroup_Guid },
        dataType: "json",

        success: function (response) {

            var comtype = [];
            var data = response;
            for (var i = 0; i < data.length; i++) {
                var obj = { guid: data[i].guid, description: data[i].description };
                comtype.push(obj);
            }
            var comid = $("#ddlcommodityTypegrp").data("kendoMultiSelect");
            comid.dataSource.data(comtype);
            debugger;


        },
        error: function (response) {
            debugger;
            alert("error");
            debugger;
        }

    });

}

$(document).ready(function () {

    var commoditygroup_Guid = $("#ddlcommoditygrp").val();
    $.ajax({
        url:"./GetNEWCascadCommodityGroup", //"@Url.Action('GetNEWCascadCommodityGroup', 'Shipment')",
        type: "POST",
        data: { commoditygroup_Guid: commoditygroup_Guid },
        dataType: "json",

        success: function (response) {

            var comtype = [];
            var data = response;
            for (var i = 0; i < data.length; i++) {
                var obj = { guid: data[i].guid, description: data[i].description };
                comtype.push(obj);
            }
            var comid = $("#ddlcommodityTypegrp").data("kendoMultiSelect");
            comid.dataSource.data(comtype);
            debugger;


        },
        error: function (response) {
            debugger;
            alert("error");
            debugger;
        }

    });

    $("#BrinksLiability").keypress(function (e) {
        if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
            $("#errormsg").html("Digits Only").show().fadeOut("slow");
            return false;
        }
    });
    $('.ddlSelect').selectize();

    $('.f1 #btnnext_shipment').on('click', function () {
        debugger
        var parent_fieldset = $(this).parents('.s1');
        var next_step = true;
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        debugger;
        $('#btnRequesterSearch').click(function () {
            debugger;

            //$('[input name=]').val($('#txtreq').val());
            $('input[name=txtreqname]').val($('#txtreq').val());
        });

        //var exeDate = kendo.toString($("#ExecutionDate").data("kendoDateTimePicker");
        if (($("#txtmawabno").val() == "")) {
            //alert("WER");
            debugger
            $("#txtmawabno").css("border", "2px solid red");

            next_step = false;
        }
        if ($("#ExeDate").val() == "") {

            $("#ExeDate").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#scheduledate").val() == "") {

            $("#scheduledate").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#txtRequester").val() == "") {

            $("#txtRequester").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#txtconsignee_customer_id").val() == "") {

            $("#txtconsignee_customer_id").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#txtOrigineSitename").val() == "") {

            $("#txtOrigineSitename").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#txtportclearence").val() == "") {

            $("#txtportclearence").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#txtofflinedestination").val() == "") {

            $("#txtofflinedestination").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#ddlcommoditygrp").val() == "") {

            $("#ddlcommoditygrp").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#ddlcommodityTypegrp").val() == "") {

            $("#ddlcommodityTypegrp").css("border", "2px solid red");
            next_step = false;

        }
        if ($("#txtNoOFPackages").val() == "") {

            $("#txtNoOFPackages").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#txtgrosswt").val() == "") {

            $("#txtgrosswt").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#ddlunit").val() == "") {

            $("#ddlunit").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#txtnetwt").val() == "") {

            $("#txtnetwt").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#ddlNetunit").val() == "") {

            $("#ddlNetunit").css("border", "2px solid red");
            next_step = false;
        }
        if ($("#txtqty").val() == "") {

            $("#txtqty").css("border", "2px solid red");
            next_step = false;
        }
        if (($("#txtmawabno").val() != "")) {

            debugger;
            var colist = [];

            var comid = $("#ddlcommodityTypegrp").data("kendoMultiSelect");
            var items = comid.value();
            debugger;

            //for (var item in items) {
            //    colist.push(item)
            //}
            for (var i = 0; i < items.length; i++) {
                var com = {
                    CommodityTypeID: items[i]
                };
                colist.push(com);
            }

            //comid.value(commoditylist);
            //alert("Welcome");
            var shipmentmodel = {
                shipmentid: $("#shipmentid").val(),
                shipmenttypeid: $("input[name = 'Selectedshipmentype']:checked").val(),
                shipper_customer_Guid: $("#hdnshipperGuid").val(),
                consignee_customer_Guid: $("#hdnconsignee").val(),
                billofentry: $("#billofentry").val(),
                pickup_customer_Guid: $("#hdnshipperGuid").val(),
                pickup_site_Guid: $("#hdnpickupsitecode").val(),
                delivery_customer_guid: $("#hdnconsignee").val(),
                delivery_site_Guid: $("#hdn_Offline_code").val(),
                origin_site_Guid: $("#hdnpickupsitecode").val(),
                destination_site_Guid: $("#hdn_Offline_code").val(),
                schedule_arrival_date: $("#scheduledate").val(),
                mawbno: $("#txtmawabno").val(),

                carrier_guid: $("#ddlcarrier").val(),
                servicetype_Guid: $("#ddlservicetype").val(),
                modeoftransportid: $("input[name = 'SelectedModeTransfers']:checked").val(),// $("#SelectedModeTransfers").val(),
                invoiceno: $("#txtInvoiceNo").val(),
                invoicedate: $("#invoice_date").val(),
                trackingno: $("#txtTrackingNo").val(),
                brinksliablity: $("#txtliability").val(),
                netweight: $("#txtnetwt").val(),
                grossweight: $("#txtgrosswt").val(),
                noofpackages: $("#txtNoOFPackages").val(),
                contentqty: $("#txtqty").val(),
                destination_duty_tax: $("#txtdestdutytax").val(),
                transport_expenses: $("#txttransportexpenses").val(),
                remarks: $("#remarks").val(),
                OtherExpense: $("#OtherExpense").val(),
                CONODNotifications: $('input[name="CONODNotifications"]:checked'),

                executiondate: $("#ExeDate").val(),
                commoditygroup_Guid: $("#ddlcommoditygrp").val(),
                shipmentcontroller_Guid: $("input[name = 'Selectedshipmentcontrol']:checked").val(),//$("#Selectedshipmentcontrol").val(),
                //commoditytypeid: $("#ddlcomodity").val(),
                _commodityList: colist
            };
            debugger;
            var shipid = $("#shipmentid").val()
            debugger;
            if (shipid != '') {
                $.ajax({
                    type: "POST",
                    url:"./UpdateShipment", //"@Url.Action('UpdateShipment','Shipment')",
                    dataType: "json",
                    contentType: "application/json",
                    data: JSON.stringify({
                        shipment: shipmentmodel
                    }),
                    error: function (response) {
                        debugger;
                        alert(response);
                        debugger;
                    },
                    success: function (response) {
                        debugger;
                        alert("Data Update Successfully");

                        debugger;
                        //Start Priyanka code
                        if (next_step) {

                            /*commented by rupali*/

                            //code for get data of shipment header(shipment ID also) in HAWB to show shipment details
                            // var shipmentid = $("#shipmentid").val();
                            var shipmentid = $("#shipmentid").val();
                            // var shipmentid = $("#shipmentid").val(); 
                            var hawbid = generateguid();
                            var modetransfer = $("#SelectedModeTransfers").val();
                            var MAWBNo = $("#txtmawabno").val();
                            var scheduledate = $("#scheduledate").val();
                            var Exedate = $("#ExeDate").val();
                            // shipmenttypeid: $("#Selectedshipmentype").val(),
                            // var shipmentTypeId = $("#Selectedshipmentype").val();
                            //var shipmentTypeId = $("#rbshiptype").val();
                            //var shipmentType = $("label[for='rbshiptype" + shipmentTypeId + "']").text().replace(/ /g, '');
                            var shipmentType = $("input[name = 'Selectedshipmentype']:checked").attr("text");
                            //var shipmentType = "Consolidated";
                            var shipperid = $("#hdnshipperGuid").val();
                            var originesite = $("#hdnpickupsitecode").val();

                            //var commodityId = $("#ddlcommoditygrp option:selected").text();
                            //var commodityTypeId = $("#ddlcommodityTypegrp option:selected").text();
                            var commodityId = $("#ddlcommoditygrp").val();
                            var CommdityName = $("#ddlcommodityTypegrp option:selected").text();
                            var commodityTypeId = $("#ddlcommodityTypegrp").val()[0];

                            var shipperName = $("#txtRequester").val();
                            var consigneeid = $("#hdnconsignee").val();
                            var consigneeName = $("#txtconsignee_customer_id").val();// $("#Pikker").text();
                            var netweightTypeId = $("#ddlNetunit").val();
                            var grossweightTypeId = $("#ddlunit").val();
                            var noofpackages = $("#txtNoOFPackages").val();
                            var contentqty = $("#txtqty").val();
                            var netweight = $("#txtnetwt").val();
                            var grossweight = $("#txtgrosswt").val();
                            //set data in HAWB details page
                            $("#HAWB_shipmentid").val(shipmentid);
                            $("#ShipmentType").text(shipmentType);
                            $("#MAWB").text(MAWBNo);
                            $("#shipperName").text(shipperName);
                            $("#ConsigneeName").text(consigneeName);
                            var origine = $("#hdnpickupsitecode").val();
                            alert(origine);
                            //check shipment type if shipment type is direct then get all commodity details
                            //and consignee name same as consignee name in shipment header

                            if (shipmentType == "Direct") {
                                debugger
                                var HAWBGrid = $("#CommodityGrd").data("kendoGrid");
                                var gridData = HAWBGrid.dataSource.data();
                                if (gridData.length > 0) {
                                    var lstdata = [];

                                    if (gridData[0].action == "UPDATE") {
                                        var objdata = {
                                            hawbid: $("#HAWBID").val(),
                                            shipmentid_Guid: shipmentid,
                                            commoditygroup_Guid: commodityId,
                                            CommdityName: CommdityName,
                                            commodity_Guid: commodityTypeId,
                                            consignee_customer_Guid: consigneeid,
                                            hawbno: MAWBNo,
                                            noofpackages: noofpackages,
                                            contentqty: contentqty,
                                            netweight: netweight,
                                            netweight_UOM_Guid: netweightTypeId,
                                            grossweight: grossweight,
                                            grossweight_UOM_Guid: grossweightTypeId,
                                            action: "UPDATE",
                                            Status: "Inserted"
                                        };
                                        lstdata.push(objdata);
                                        HAWBGrid.dataSource.data(lstdata);

                                    }
                                    else if (gridData[0].action == "New") {
                                        var objdata = {
                                            hawbid: hawbid,
                                            shipmentid_Guid: shipmentid,
                                            commoditygroup_Guid: commodityId,
                                            CommdityName: CommdityName,
                                            commodity_Guid: commodityTypeId,
                                            consignee_customer_Guid: consigneeid,
                                            hawbno: MAWBNo,
                                            noofpackages: noofpackages,
                                            contentqty: contentqty,
                                            netweight: netweight,
                                            netweight_UOM_Guid: netweightTypeId,
                                            grossweight: grossweight,
                                            grossweight_UOM_Guid: grossweightTypeId,
                                            action: "New",
                                            Status: ""
                                        };
                                        lstdata.push(objdata);
                                        HAWBGrid.dataSource.data(lstdata);

                                    }
                                }

                                else {
                                    HAWBGrid.dataSource.add(
                                        {

                                            "hawbid": hawbid,
                                            "shipmentid_Guid": shipmentid,
                                            "commoditygroup_Guid": commodityId,
                                            "consignee_customer_Guid": consigneeid,
                                            "hawbno": MAWBNo,
                                            "noofpackages": noofpackages,
                                            "contentqty": contentqty,
                                            "netweight": netweight,
                                            "netweight_UOM_Guid": netweightTypeId,
                                            "grossweight": grossweight,
                                            "grossweight_UOM_Guid": grossweightTypeId,
                                            "commodity_Guid": commodityTypeId,
                                            "action": "New",
                                            "CommdityName": CommdityName

                                        });

                                }
                                //and add this data to HAWB grid as row and disable add new record button and delete button of that row
                                $("#CommodityGrd .k-grid-toolbar").hide();
                                $("#CommodityGrd .k-grid-edit").hide();
                                $("#CommodityGrd .k-grid-delete").hide();

                            }
                            else {
                                var HAWBGrid = $("#CommodityGrd").data("kendoGrid");
                                // HAWBGrid.dataSource.data([]);
                                $("#CommodityGrd .k-grid-toolbar").show();
                                //  $("#CommodityGrd .k-grid-delete").show();
                            }

                            //else if shipment type is consolidate then get commodity name as selected in HAWB grid

                            //and in consignee name dropdown get only that consignee details which location is same as delivery location in shipment header

                            /*end commented by rupali*/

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
                        //End priyanka code
                    }
                });
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "./InsertShipment",
                    dataType: "json",
                    contentType: "application/json",
                    data: JSON.stringify({
                        shipment: shipmentmodel
                    }),
                    error: function (response) {
                        debugger;
                        alert(response);
                        debugger;
                    },
                    success: function (response) {
                        debugger;
                        $("#shipmentid").val(response);
                        alert("Data Save Successfully");
                        debugger;

                        //Start Priyanka code
                        if (next_step) {

                            /*commented by rupali*/

                            //code for get data of shipment header(shipment ID also) in HAWB to show shipment details
                            // var shipmentid = $("#shipmentid").val();
                            var shipmentid = $("#shipmentid").val();
                            // var shipmentid = $("#shipmentid").val(); 
                            var hawbid = generateguid();
                            var modetransfer = $("#SelectedModeTransfers").val();
                            var MAWBNo = $("#txtmawabno").val();
                            var scheduledate = $("#scheduledate").val();
                            var Exedate = $("#ExeDate").val();
                            // var shipmentTypeId = $("#Selectedshipmentype").val();
                            //var shipmentTypeId = $("#rbshiptype").val();
                            // var shipmentType = $("label[for='rbshiptype" + shipmentTypeId + "']").text().replace(/ /g, '');
                            var shipmentType = $("input[name = 'Selectedshipmentype']:checked").attr("text");
                            //var shipmentType = "Consolidated";
                            var shipperid = $("#hdnshipperGuid").val();
                            var originesite = $("#hdnpickupsitecode").val();


                            //var commodityId = $("#ddlcommoditygrp option:selected").text();
                            //var commodityTypeId = $("#ddlcommodityTypegrp option:selected").text();
                            var commodityId = $("#ddlcommoditygrp").val();
                            var CommdityName = $("#ddlcommodityTypegrp option:selected").text();
                            var commodityTypeId = $("#ddlcommodityTypegrp").val()[0];


                            var shipperName = $("#txtRequester").val();
                            var consigneeid = $("#hdnconsignee").val();
                            var consigneeName = $("#txtconsignee_customer_id").val();// $("#Pikker").text();
                            var netweightTypeId = $("#ddlNetunit").val();
                            var grossweightTypeId = $("#ddlunit").val();
                            var noofpackages = $("#txtNoOFPackages").val();
                            var contentqty = $("#txtqty").val();
                            var netweight = $("#txtnetwt").val();
                            var grossweight = $("#txtgrosswt").val();
                            //set data in HAWB details page
                            $("#HAWB_shipmentid").val(shipmentid);
                            $("#ShipmentType").text(shipmentType);
                            $("#MAWB").text(MAWBNo);
                            $("#shipperName").text(shipperName);
                            $("#ConsigneeName").text(consigneeName);
                            var origine = $("#hdnpickupsitecode").val();
                            alert(origine);
                            //check shipment type if shipment type is direct then get all commodity details
                            //and consignee name same as consignee name in shipment header

                            if (shipmentType == "Direct") {
                                debugger
                                var HAWBGrid = $("#CommodityGrd").data("kendoGrid");
                                var gridData = HAWBGrid.dataSource.data();
                                if (gridData.length > 0) {
                                    var lstdata = [];

                                    if (gridData[0].action == "UPDATE") {
                                        var objdata = {
                                            hawbid: $("#HAWBID").val(),
                                            shipmentid_Guid: shipmentid,
                                            commoditygroup_Guid: commodityId,
                                            CommdityName: CommdityName,
                                            commodity_Guid: commodityTypeId,
                                            consignee_customer_Guid: consigneeid,
                                            hawbno: MAWBNo,
                                            noofpackages: noofpackages,
                                            contentqty: contentqty,
                                            netweight: netweight,
                                            netweight_UOM_Guid: netweightTypeId,
                                            grossweight: grossweight,
                                            grossweight_UOM_Guid: grossweightTypeId,
                                            action: "UPDATE",
                                            Status: "Inserted"
                                        };
                                        lstdata.push(objdata);
                                        HAWBGrid.dataSource.data(lstdata);

                                    }
                                    else if (gridData[0].action == "New") {
                                        var objdata = {
                                            hawbid: hawbid,
                                            shipmentid_Guid: shipmentid,
                                            commoditygroup_Guid: commodityId,
                                            CommdityName: CommdityName,
                                            commodity_Guid: commodityTypeId,
                                            consignee_customer_Guid: consigneeid,
                                            hawbno: MAWBNo,
                                            noofpackages: noofpackages,
                                            contentqty: contentqty,
                                            netweight: netweight,
                                            netweight_UOM_Guid: netweightTypeId,
                                            grossweight: grossweight,
                                            grossweight_UOM_Guid: grossweightTypeId,
                                            action: "New",
                                            Status: ""
                                        };
                                        lstdata.push(objdata);
                                        HAWBGrid.dataSource.data(lstdata);

                                    }
                                }

                                else {
                                    HAWBGrid.dataSource.add(
                                        {

                                            "hawbid": hawbid,
                                            "shipmentid_Guid": shipmentid,
                                            "commoditygroup_Guid": commodityId,
                                            "consignee_customer_Guid": consigneeid,
                                            "hawbno": MAWBNo,
                                            "noofpackages": noofpackages,
                                            "contentqty": contentqty,
                                            "netweight": netweight,
                                            "netweight_UOM_Guid": netweightTypeId,
                                            "grossweight": grossweight,
                                            "grossweight_UOM_Guid": grossweightTypeId,
                                            "commodity_Guid": commodityTypeId,
                                            "action": "New",
                                            "CommdityName": CommdityName

                                        });

                                }
                                //and add this data to HAWB grid as row and disable add new record button and delete button of that row
                                $("#CommodityGrd .k-grid-toolbar").hide();
                                $("#CommodityGrd .k-grid-edit").hide();
                                $("#CommodityGrd .k-grid-delete").hide();

                            }
                            else {
                                var HAWBGrid = $("#CommodityGrd").data("kendoGrid");
                                // HAWBGrid.dataSource.data([]);
                                $("#CommodityGrd .k-grid-toolbar").show();
                                //  $("#CommodityGrd .k-grid-delete").show();
                            }

                            //else if shipment type is consolidate then get commodity name as selected in HAWB grid

                            //and in consignee name dropdown get only that consignee details which location is same as delivery location in shipment header

                            /*end commented by rupali*/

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
                        //End priyanka code

                    }
                });
            }
        }


        else {
            //TO write code for Validation SHipmenrt creation
        }
    });




    //$("#btnHAWBDelete").on("click", function () {
    //    var grid = $("#CommodityGrd").data("kendoGrid");
    //    var dataitem = grid.dataItem(grid.select());
    //    if (dataitem != null) {
    //        var r = confirm("Are you sure you want to Delete this record?");
    //        if (r == true) {

    //            grid.dataSource.remove(dataitem);
    //            grid.dataSource.sync();
    //        }
    //    }
    //    else {
    //        alert("please select record");
    //    }
    //})
  //.data("kendoWindow").center().open();
});