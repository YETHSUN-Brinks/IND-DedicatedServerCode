
function scroll_to_class(element_class, removed_height) {
    var scroll_to = $(element_class).offset().top - removed_height;
    if ($(window).scrollTop() != scroll_to) {
        $('html, body').stop().animate({ scrollTop: scroll_to }, 0);
    }
}

function bar_progress(progress_line_object, direction) {
    var number_of_steps = progress_line_object.data('number-of-steps');
    var now_value = progress_line_object.data('now-value');
    var new_value = 0;
    if (direction == 'right') {
        new_value = now_value + (100 / number_of_steps);
    }
    else if (direction == 'left') {
        new_value = now_value - (100 / number_of_steps);
    }
    progress_line_object.attr('style', 'width: ' + new_value + '%;').data('now-value', new_value);
}
window.deleteSingleInvoice = function (e) {

    e.preventDefault();

    var checkSession = funCheckSession();
    if (checkSession !== 'false') return;

    var grid = $("#grdmultipleinvoicelist").data("kendoGrid");
    if (!grid) return;

    var row = $(e.currentTarget).closest("tr");
    var dataItem = grid.dataItem(row);

    var emptyGuid = "00000000-0000-0000-0000-000000000000";

    if (!dataItem || !dataItem.shipmentinvoiceid ||
        dataItem.shipmentinvoiceid === emptyGuid) {

        if (dataItem) {
            grid.dataSource.remove(dataItem);
            handleEmptyGrid(grid);
        }
        return;
    }

    if (!confirm("Are you sure you want to delete this invoice?")) return;

    var controller = window.location.pathname.split('/')[1];
    var deleteUrl = "/" + controller + "/RichemontShipment/DeleteInvoicesFromSession";

    $.ajax({
        url: deleteUrl,
        type: 'POST',
        data: JSON.stringify([dataItem.shipmentinvoiceid]),
        contentType: 'application/json',
        success: function (res) {
            if (res && res.success) {
                grid.dataSource.remove(dataItem);

                handleEmptyGrid(grid);

                swal("Deleted successfully.");
            }
        },
        error: function () {
            swal("Error deleting invoice.");
        }
    });
};
function handleEmptyGrid(grid) {

    var remaining = grid.dataSource.data().length;

    if (remaining === 0) {
        $("#multiinvoice").hide();
    }
}
jQuery(document).ready(function () {

    /*
        Fullscreen background
    */
    //$.backstretch("assets/img/backgrounds/1.jpg");

    //$('#top-navbar-1').on('shown.bs.collapse', function(){
    //	$.backstretch("resize");
    //});
    //$('#top-navbar-1').on('hidden.bs.collapse', function(){
    //	$.backstretch("resize");
    //});

    /*
        Form
    */
    //$('.f1 fieldset:first').fadeIn('slow');
    //$('.f1 .s1:first').fadeIn('slow');
    $('.f1 .s1:first').fadeIn('slow');
    // $(this).parents('.f1').find('.s1:first').fadeIn('slow');

    //$('.f1 input[type="text"], .f1 input[type="password"], .f1 textarea').on('focus', function() {
    //	$(this).removeClass('input-error');
    //});

    // next step
    //$('.f1 .btn-next').on('click', function () {
    //    debugger
    //     // var parent_fieldset = $(this).parents('fieldset');
    //      var parent_fieldset = $(this).parents('.s1'); 
    //  	var next_step = true;
    //  	// navigation steps / progress steps
    //  	var current_active_step = $(this).parents('.f1').find('.f1-step.active');
    //  	var progress_line = $(this).parents('.f1').find('.f1-progress-line');

    //  	// fields validation
    //  	//parent_fieldset.find('input[type="text"], input[type="password"], textarea').each(function() {
    //   //   parent_fieldset.find('input[type="text"]').each(function () {
    //  	//	if( $(this).val() == "" ) {
    //  	//		$(this).addClass('input-error');
    //  	//		next_step = false;
    //  	//	}
    //  	//	else {
    //  	//		$(this).removeClass('input-error');
    //  	//	}
    //  	//});
    //  	// fields validation



    //  	if( next_step ) {
    //          parent_fieldset.fadeOut(400, function () {
    //              debugger
    //  			// change icons
    //  			current_active_step.removeClass('active').addClass('activated').next().addClass('active');
    //  			// progress bar
    //  			bar_progress(progress_line, 'right');
    //  			// show next step
    //   		$(this).next().fadeIn();
    //   		// scroll window to beginning of the form
    //  			scroll_to_class( $('.f1'), 20 );
    //   	});
    //  	}

    //  });


    // previous step
    $('.f1 .btn-previous').on('click', function (e) {
        debugger
        e.preventDefault();
        e.stopPropagation();
        // navigation steps / progress steps
        var current_active_step = $(this).parents('.f1').find('.f1-step.active');
        var progress_line = $(this).parents('.f1').find('.f1-progress-line');

        $(this).parents('.s1').fadeOut(400, function () {
            // change icons
            current_active_step.removeClass('active').prev().removeClass('activated').addClass('active');
            // progress bar
            bar_progress(progress_line, 'left');
            // show previous step
            $(this).prev().fadeIn();
            // scroll window to beginning of the form
            scroll_to_class($('.f1'), 20);
        });
    });

    // submit
    //$('.f1').on('submit', function (e) {
    //    debugger
    //  	// fields validation
    //  	//$(this).find('input[type="text"], input[type="password"], textarea').each(function() {
    //   //   $(this).find('input[type="text"]').each(function () {
    //  	//	if( $(this).val() == "" ) {
    //  	//		e.preventDefault();
    //  	//		$(this).addClass('input-error');
    //  	//	}
    //  	//	else {
    //  	//		$(this).removeClass('input-error');
    //  	//	}
    //  	//});
    //  	// fields validation

    //  });


});
