$(document).ready(function () {
    $('.ajax-loader').hide();
    $('.modal-link').fadeIn();
    $("form:not(.form-paginated):not(.form-filter)").off('submit').on("submit",
        function (e) {
            $(this).validate();
            if ($(this).valid()) {
                $('.btn-success').prop('disabled', 'disabled');
                $('.ajax-loader-next').show();
            } else {
                return false;
            }
        });
    $('.responsive-scrollbar').width($('.table-responsive table').width() - 50);
    $(".responsive-wrapper").scroll(function () {
        $(".table-responsive")
            .scrollLeft($(".responsive-wrapper").scrollLeft());
    });
    $(".table-responsive").scroll(function () {
        $(".responsive-wrapper")
            .scrollLeft($(".table-responsive").scrollLeft());
    });
    $("body").on("submit", '.modal form',
        function (e) {
            $(this).validate();
            if ($(this).valid()) {
                $('.btn-success,.btn-primary').prop('disabled', 'disabled');
                $('.ajax-loader-next').show();
            } else {
                return false;
            }
        });
    if ($(window).width() < 767) {
        $('body').removeClass('nav-sm');
        $('body').addClass('nav-md');
        $('.ajax-loader').hide();
    } else {
        $('body').addClass('nav-sm');
        $('body').removeClass('nav-md');
    }
    setTimeout(function () {
        $('.col-md-3.left_col').height($('.main_container').height());
    }, 1000);

    $('.with-other').on('change', function () {
        var selected = $(this).find('option:selected').text();
        if (selected.indexOf('Other') > -1) {
            $(this).parent().find('.form-control-other').prop("disabled", false);
            $(this).parent().find('.form-control-other').rules('add', { required: true });
            $(this).parent().find('.other-cont').fadeIn();
        } else {
            $(this).parent().find('.form-control-other').prop('disabled', 'disabled');
            $(this).parent().find('.other-cont').fadeOut();
            $(this).parent().find('.form-control-other').rules('remove', 'required');;
        }
    });

    $('.lnk-modal').fadeIn();
    var n = '<div class="modal-dialog"><div class="modal-content"><div class="modal-header bg-success preloader"><h4 class="modal-title text-center">Loading....<\/h4><\/div><div class="modal-body"><p class="text-center"> <i class="fa  fa-cog fa-spin fa-3x fa-fw"><\/i><span class="sr-only">Loading...<\/span> <\/p><\/div><div class="modal-footer"><button type="button" class="btn btn-default pull-left" data-bs-dismiss="modal">Close<\/button><\/div><\/div><\/div>';
    $('.no-typing').keydown(function (e) {
        e.preventDefault();
        return false;
    });
    $('body').on("click", ".btn-approve-status", function () {
        $('#action').val('4');
    });
    $('body').on("click", ".btn-reject-status", function () {
        if ($('#Notes').val() === '') {
            $('.notes-error').fadeIn();
            return false;
        }
        $('.notes-error').fadeOut();
        $('#action').val('5');
    });
    $('body').on("click", ".btn-save-with-notes", function () {
        if ($(this).parents('form').find('#Notes').val() === '') {
            $('.notes-error').fadeIn();
            return false;
        }
        $('.notes-error').fadeOut();
        $('#action').val('3');
    });
    $('body').on("click", ".btn-approve", function () {
        $('#action').val('3');
    });
    $('.btn-filter-report').on("click", function () {
        $('#Option').val('filter');
        // alert($('#Option').val());
    });
    $('.btn-export ').on("click", function () {
        $('#Option').val('export');
        //alert($('#Option').val());
    });

    $('body').on("click", ".btn-reject", function () {
        if ($('#Notes').val() === '') {
            $('.notes-error').fadeIn();
            return false;
        }
        $('.notes-error').fadeOut();
        $('#action').val('4');
    });
    $('.modal-link,.lnk-modal').off('click').on("click", function (t) {
        t.preventDefault();
        $("#popup").html(n);
        $("#popup").load($(this).attr("href"), function (response, status, xhr) {
            if (status === "success" && xhr.responseURL && xhr.responseURL !== $(this).attr("href")) {
                window.location.href = xhr.responseURL;
                return;
            }
            $(".checkbox").each(function () {
                if ($(this).prop("checked") === false) {
                    $(this).after('<input type="hidden" name="' + $(this).attr("name") + '" value="false">');
                }
            });
        });
        $("#popup").modal?.("show");
        $("#popup").modal?.({ keyboard: 0 });
    });
    $("#check-all").click(function () {
        if ($(this).prop("checked") === true) {
            $('.table input:checkbox').prop('checked', true);
        } else {
            $('.table input:checkbox').prop('checked', false);
        }
    });

    var col1Heigth = $('.col-one').height();
    var col2Heigth = $('.col-two').height();
    if (col1Heigth > col2Heigth) {
        $('.col-two').height(col1Heigth);
    } else {
        $('.col-one').height(col2Heigth);
    }
    try {
        var today = new Date().toISOString().split('T')[0];
        $('.date').flatpickr({
            format: 'YYYY/MM/DD',
            maxDate: today,
            useCurrent: false
        });
        $('.date-future').flatpickr({
            format: 'YYYY/MM/DD',
            useCurrent: false
        });
        $(".months").flatpickr({
            format: 'MMM YYYY',
            viewMode: 'months'
        });
        $('.input-daterange .start').flatpickr(
            {
                format: "YYYY-MM-DD"
            });
        $('.input-daterange .start').flatpickr({
            useCurrent: false,
            format: "YYYY-MM-DD"
        });
        $(".input-daterange .start").on("dp.change", function (e) {
            $('.input-daterange .end').data("flatpickr").minDate(e.date);
        });
        $(".input-daterange .end").on("dp.change", function (e) {
            $('.input-daterange .start').data("flatpickr").maxDate(e.date);
        });
    } catch (error) {
        // Code to handle the exception
        console.error('An error occurred:', error);
    }
    //$('.date').flatpickr({
    //    format: 'YYYY/MM/DD',
    //    // maxDate: moment(),
    //    useCurrent: false
    //});

    //$('select[multiple]').multiselect({
    //    enableFiltering: false,
    //    includeSelectAllOption: true
    //});

    $('.pagination a:not(.get .pagination a)').on('click', function () {
        var page = $.urlParam($(this).attr('href'), 'page');
        $('#pagination-page').val(page);
        $('#Option').val('filter');
        $('.form-paginated').trigger('submit');
        return false;
    });
    $.urlParam = function (url, shows) {
        var results = new RegExp('[\\?&]' + shows + '=([^&#]*)').exec(url);
        if (!results) { return 0; } return results[1] || 0;
    }
    $('.nav.side-menu .parent')
        .hover(function () {
            $(this).find('ul').stop().slideDown();
        }, function () {
            $(this).find('ul').stop().slideUp();
        });
    $('.child_menu').removeAttr('style');
    $('#sidebar-menu li.active').addClass('current-page');
    $('#sidebar-menu li.current-page').removeClass('active');
    $("#check-all").click(function () {
        if ($(this).prop("checked") === true) {
            $('.table input:checkbox').prop('checked', true);
            $('.table input.form-control').prop('disabled', false);
        } else {
            $('.table input:checkbox').prop('checked', false);
            $('.table input.form-control').prop('disabled', true);
        }
    });
    $(".ben-checkbox").click(function () {
        if ($(this).prop("checked") === true) {
            $(this).parent().parent().find('.form-control').prop('disabled', false);
            $(this).parent().parent().find('.form-control').rules("add", "required");
        } else {
            $(this).parent().parent().find('.form-control').prop('disabled', true);
        }
    });
    $('.btn-reset').on('click',
        function (e) {
            e.preventDefault();
            $('.filter-list').val('').trigger('change');
            $('.filter-list option').removeAttr('selected');
            $('.select-searchable').val('').trigger('change');
            $('.select-searchable option').removeAttr('selected');

            $(':input').each(function () {
                var type = this.type;
                var tag = this.tagName.toLowerCase(); // normalize case
                // to reset the value attr of text inputs,
                // password inputs, fileUpload and textareas
                if (type === 'text' || type === 'password' || tag === 'textarea' || type === 'file')
                    this.value = "";
                // checkboxes and radios need to have their checked state cleared
                //else if (type == 'radio')
                //    this.checked = false;
                else if (type === 'checkbox')
                    this.checked = false;
                // select elements need to have their 'selectedIndex' property set to -1
                // (this works for both single and multiple select elements)
                else if (tag === 'select') {
                    this.selectedIndex = 0;
                }
            });
            $(':input.multiple').each(function () {
                this.selectedIndex = -1;
                $('.multiselect-selected-text').text('None selected');
            });
            window.location = window.location;
            //location.reload();

            return false;
        });
    //if ($('#DisabilityTypeId').val() === null) {
    //    $('#DisabilityRequires24HrCareId,#DisabilityCaregiverId').prop('disabled', 'disabled');
    //} else {
    //    $('#DisabilityRequires24HrCareId,#DisabilityCaregiverId').prop("disabled", false);
    //}

    $('.change-form,.complaint-form').on('submit', function (e) {
        var failed = false;

        if ($('.supporting-document').val() !== undefined && $('.supporting-document').val().toLowerCase().indexOf(".pdf") < 0) {
            $('.form-error').fadeIn();
            failed = true;
        } else {
            $('.form-error').fadeOut();
        }

        if (failed === true) {
            e.preventDefault();
            return false;
        }
    });
    $('.edit-change-form,.edit-complaint-form').on('submit', function (e) {
        var failed = false;
        if ($('.supporting-document').val().length !== 0 && $('.supporting-document').val().toLowerCase().indexOf(".pdf") < 0) {
            $('.form-error').fadeIn();
            failed = true;
        } else {
            $('.form-error').fadeOut();
        }

        if (failed === true) {
            e.preventDefault();
            return false;
        }
    });
    $('#table,#table-only').DataTable({
        // dom: 'lBfrtip',
        dom: 'rtip',
        "pageLength": 10,
        "order": [],
        "ordering": false,
        "oLanguage": {
            "oPaginate": {
                "sPrevious": "<i class='fa fa-angle-double-left'></i>",
                "sNext": "<i class='fa fa-angle-double-right'></i>"
            }
        }
    });
    $('#table-filter,.table-filter').DataTable({
        // dom: 'lBfrtip',
        dom: 'lfrtip',

        "pageLength": 10,
        "order": [],
        "ordering": false,
        "oLanguage": {
            "oPaginate": {
                "sPrevious": "<i class='fa fa-angle-double-left'></i>",
                "sNext": "<i class='fa fa-angle-double-right'></i>"
            }
        },
    });
    $('#table-sort,.table-sort').DataTable({
        // dom: 'lBfrtip',
        dom: 'lfrtip',
        "pageLength": 10,
        "oLanguage": {
            "oPaginate": {
                "sPrevious": "<i class='fa fa-angle-double-left'></i>",
                "sNext": "<i class='fa fa-angle-double-right'></i>"
            }
        },
    });

    // Handle form submission event
    $('.datatable-form').on('submit', function (e) {
        var form = this;
        // Encode a set of form elements from all pages as an array of names and values
        var table = $('#table-filter').DataTable();
        var params = table.$('input,select,textarea').serializeArray();
        // Iterate over all form elements
        console.log(params);
        alert('');
        $.each(params, function () {
            // If element doesn't exist in DOM
            if (!$.contains(document, form[this.name])) {
                // Create a hidden element
                $(form).append(
                    $('<input>')
                        .attr('type', 'hidden')
                        .attr('name', this.name)
                        .val(this.value)
                );
            }
        });
    });
    $(document).on("change", ".get-counties",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CountyId").html("");
            $("#CountyId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetCounties/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#CountyId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-towns",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#TownId").html("");
            $("#TownId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetTowns/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#TownId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-communities",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CommunityId").html("");
            $("#CommunityId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetCommunities/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#CommunityId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-partnerenumerators",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#EnumeratorId").html("");
            $("#EnumeratorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetPartnerEnumerators/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#EnumeratorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });


    $(document).on("change", ".get-parnerdevices",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DeviceId").html("");
            $("#DeviceId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetPartnerDevices/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DeviceId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-villages",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#VillageId").html("");
            $("#VillageId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetVillages/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#VillageId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-multipleregions",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#RegionId").html("");
            $(".multiple").multiselect("rebuild");
            if ($(this).val() !== "") {
                $("#StatesId").val("[" + $(this).val() + "]");
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetMultipleRegions/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#RegionId").append($('<option></option>').val(this.id).html(this.name));
                        });
                        $(".multiple").multiselect("rebuild");
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-multiplecommunities",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CommunityId").html("");
            $(".multiple").multiselect("rebuild");
            if ($(this).val() !== "") {
                $("#DistrictsId").val("[" + $(this).val() + "]");
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetMultipleCommunities/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#CommunityId").append($('<option></option>').val(this.id).html(this.name));
                        });
                        $(".multiple").multiselect("rebuild");
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });


    $(document).on("change", ".get-multipledistricts",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $(".multiple").multiselect("rebuild");
            if ($(this).val() !== "") {
                $("#RegionsId").val("[" + $(this).val() + "]");
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetMultipleDistricts/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                        $(".multiple").multiselect("rebuild");
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-districts",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $("#DistrictId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetDistricts/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });


    $(document).on("change", ".get-reporterdistricts",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#ReporterDistrictId").html("");
            $("#ReporterDistrictId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetDistricts/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#ReporterDistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });


    $(document).on("change", ".get-districts-by-state",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $("#DistrictId").append("<option value=''> Select </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetDistrictsByState/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DistrictId").append($('<option></option>').val(this.id).html(this.name));
                            $("#ReporterDistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-multiple-districts-by-state",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $(".multiple").multiselect("rebuild");
            if ($(this).val() !== "") {
                $("#RegionsId").val("[" + $(this).val() + "]");
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetMultipleDistrictsByState/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                        $(".multiple").multiselect("rebuild");
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-centres",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#RegistrationCentreId,#RegistrationPointId").html("");
            $("#RegistrationCentreId,#RegistrationPointId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetCentres/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#RegistrationCentreId,#RegistrationPointId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-supervisors",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#SupervisorId").html("");
            $("#SupervisorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetSupervisors/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#SupervisorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-enumerators",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#EnumeratorId").html("");
            $("#EnumeratorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetEnumerators/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#EnumeratorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-thirdpartysupervisors",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#SupervisorId").html("");
            $("#SupervisorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetThirdPartySupervisors/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#SupervisorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-thirdpartyenumerators",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#EnumeratorId").html("");
            $("#EnumeratorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetThirdPartyEnumerators/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#EnumeratorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-access-level",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetAccessLevel/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $('.geo').hide();
                        $('.' + data).show();
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });


}); /*Closing document.ready*/

var app = angular.module("clientApp", ["AxelSoft", "ngSanitize"]);
app.controller('clientCtrl', ['$scope', '$http', '$filter', function (scope, http, filter) {
    var rootUrl = $('#RootUrl').val();
    var ajaxError = function (object) {
        console.log("An error has occured processing your request.");
        hideLoader();
    };
    var ajaxAlways = function (object) {
        hideLoader();
    };
    scope.duration = -1;
    scope.count = $('#count').val();
}]);



function hideLoader() {
    $('.ajax-loader ').fadeOut();
}

$('#select_all').on('click', function () {
    if (this.checked) {
        $('.checkbox').each(function () {
            this.checked = true;
        });
    } else {
        $('.checkbox').each(function () {
            this.checked = false;
        });
    }
});
$('.checkbox').on('click', function () {
    if ($('.checkbox:checked').length == $('.checkbox').length) {
        $('#select_all').prop('checked', true);
    } else {
        $('#select_all').prop('checked', false);
    }
});
function showLoader() {
    $('.ajax-loader').fadeIn();
}
function loadLoader() {
    $('.ajax-loader ').show();
}

function hideLoader() {
    $('.ajax-loader').fadeOut();
}
var ajaxError = function (object) {
    console.log("An error has occured processing your request.");
    hideLoader();
};
var ajaxAlways = function (object) {
    hideLoader();
};
function indexByKeyValue(arraytosearch, key, valuetosearch) {
    for (var i = 0; i < arraytosearch.length; i++) {
        if (arraytosearch[i][key] == valuetosearch) {
            return i;
        }
    }
    return null;
}