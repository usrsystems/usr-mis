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

    $('.lnk-modal').fadeIn();
    var n = '<div class="modal-dialog"><div class="modal-content"><div class="modal-header bg-success preloader"><h4 class="modal-title text-center">Loading....<\/h4><\/div><div class="modal-body"><p class="text-center"> <i class="fa  fa-cog fa-spin fa-3x fa-fw"><\/i><span class="sr-only">Loading...<\/span> <\/p><\/div><div class="modal-footer"><button type="button" class="btn btn-default pull-left" data-bs-dismiss="modal">Close<\/button><\/div><\/div><\/div>';
    $('.no-typing').keydown(function (e) {
        e.preventDefault();
        return false;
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

            if (status === "error") {
                $("#popup").html(
                    `<div class="alert alert-danger">
                Failed to load. (${xhr.status} ${xhr.statusText})
             </div>`
                );
            }
        });
        $("#popup").modal?.("show");
        $("#popup").modal?.({ keyboard: 0 });
    });


    $('#TypeId').on('change', function () {

    });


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

    $(".date-picker").flatpickr({
        allowInput: true,
        format: 'YYYY/MM/DD',
        useCurrent: false
    });
    var today = new Date().toISOString().split('T')[0];
    $('.date-future').flatpickr({
        format: 'YYYY/MM/DD',
        useCurrent: false,
        minDate: today
    });
    $('.date-past').flatpickr({
        format: 'YYYY/MM/DD',
        useCurrent: false,
        maxDate: today
    });
    $(".date-picker-icon").click(function (e) {
        e.target.siblings(".date-picker").click();
    });

    $('select[multiple]').multiselect({
        buttonClass: 'form-select',
        templates: {
            button: '<button type="button" class="multiselect dropdown-toggle" data-bs-toggle="dropdown"><span class="multiselect-selected-text"></span></button>',
            optionGroup: '<button type="button" class="multiselect-group dropdown-item fw-semibold text-bg-primary"></button>',
            buttonGroup: '<div class="multiselect-buttons btn-group" style="display:flex;"></div>',
        },
        enableFiltering: true,
        includeFilterClearBtn: true,
        enableCaseInsensitiveFiltering: true,
        includeSelectAllOption: true,
        selectAllText: 'Select All',
        maxHeight: 300,
        nonSelectedText: "None Selected",
        disableIfEmpty: true,
        enableClickableOptGroups: true,
        enableCollapsibleOptGroups: true,
        collapseOptGroupsByDefault: true,
        widthSynchronizationMode: 'ifPopupIsSmaller'
    });

    function groupBy(objectArray, property) {
        return objectArray.reduce((acc, obj) => {
            const key = obj[property];
            if (!acc[key]) {
                acc[key] = [];
            }
            acc[key].push(obj);
            return acc;
        }, {});
    }

    function setMultiGroupMultiselect(json, selectElementId, optGroupSuffix = "") {
        const groupedCommunities = groupBy(json, 'group');
        for (const groupName in groupedCommunities) {
            if (groupedCommunities.hasOwnProperty(groupName)) {
                const communitiesInGroup = groupedCommunities[groupName];

                // Create a new <optgroup> element
                const $optgroup = $('<optgroup></optgroup>').attr('label', groupName + optGroupSuffix);

                // Append options for each community within this group
                communitiesInGroup.forEach(community => {
                    const $option = $('<option></option>')
                        .val(community.id)
                        .text(community.name);
                    $optgroup.append($option);
                });

                // Append the optgroup to the select element
                $(selectElementId).append($optgroup);
            }
        }
        $(".multiple").multiselect("rebuild");
    }

    function setMultiGroupMultiselectPopulation(json, selectElementId, optGroupSuffix = "") {
        const groupedCommunitiesPopulation = json[0].totalPopulation;
        try {
            // Calculate the value and convert to integer
            const populationValue = Math.floor(Number(groupedCommunitiesPopulation) / 6);
            const fullNumberValue = Math.round(populationValue); // Rounds to nearest integer

            $(selectElementId).val(fullNumberValue.toString());


        } catch (error) {
            console.error('Error setting population value:', error);
    
            $(selectElementId).val('0'); // Set default value on error

        }
        

    }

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

    $(document).on("change", ".get-communities", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CommunityId").html("");
            $("#CommunityId").append("<option value=''> All </option>");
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


    $(document).on("change", ".get-partnerdevices",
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

    $(document).on("change", ".get-villages", function (e) {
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

    $(document).on("change", ".get-regions", function (e) {
        var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
        $("#RegionId").html("");
        $("#RegionId").append("<option value=''> All </option>");
        if ($(this).val() !== "") {
            $(this).parent().append(working);
            $.ajax({
                url: "/Data/GetRegions/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#RegionId").append($('<option></option>').val(this.id).html(this.name));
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

    $(document).on("change", ".get-regions-secondary", function (e) {
        var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
        $("#RegionIdSecondary").html("");
        $("#RegionIdSecondary").append("<option value=''> All </option>");
        if ($(this).val() !== "") {
            $(this).parent().append(working);
            $.ajax({
                url: "/Data/GetRegions/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#RegionIdSecondary").append($('<option></option>').val(this.id).html(this.name));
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

    $(document).on("change", ".get-multiple-districts-by-state-cluster",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictIds").html("");
            $(".multiple").multiselect("rebuild");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetMultipleDistrictsByState/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DistrictIds").append($('<option></option>').val(this.id).html(this.name));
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

    $(document).on("change", ".get-multipleregions", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#RegionIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Data/GetMultipleRegions/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#RegionIds").append($('<option></option>').val(this.id).html(this.name));
                    });
                    $(".multiple").multiselect("rebuild");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#RegionIds").val([]);
            $("#RegionIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#RegionIds").trigger('change');
        }
    });

    $(document).on("change", ".get-multiplecommunities", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CommunityIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Data/GetMultipleCommunities/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#CommunityIds").append($('<option></option>').val(this.id).html(this.name));
                    });
                    $(".multiple").multiselect("rebuild");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#CommunityIds").val([]);
            $("#CommunityIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#CommunityIds").trigger('change');
        }
    });

    $(document).on("change", ".get-multiple-communities-grouped", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CommunityIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Data/GetMultipleCommunitiesGrouped/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    setMultiGroupMultiselect(json, "#CommunityIds", " District");
                    //setMultiGroupMultiselectPopulation(json, "#ClusterHouseholdPolution", " District");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#CommunityIds").val([]);
            $("#CommunityIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#CommunityIds").trigger('change');
        }
    });




    $(document).on("change", ".get-multiple-communities-grouped-population", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            //$("#CommunityIds").html("");
            //$(".multiple").multiselect("rebuild");
            $(this).parent().append(working);

            // Array to store all population promises
            const populationPromises = [];
            let totalPopulation = 0;

            // Loop through each selected community ID
            selected.forEach(communityId => {
                populationPromises.push(
                    new Promise((resolve) => {
                        $.ajax({
                            url: `/Data/GetCommunitiesHouseholdsCluster/${communityId}`,
                            dataType: "json",
                            success: function (json) {
                                const population = json[0]?.communitypopulation || 0;
                                resolve(population);
                            },
                            error: function () {
                                resolve(0); // Resolve with 0 if there's an error
                            },
                            complete: function () {
                                $("#spin").remove();
                            }
                        });
                    }
                    ));

            });

            // Wait for all population requests to complete
            Promise.all(populationPromises)
                .then(populations => {
                    // Sum all populations
                    totalPopulation = populations.reduce((sum, pop) => sum + pop, 0);

                    try {
                        // Calculate the value and convert to integer
                        const populationValue = Math.floor(Number(totalPopulation) / 6);
                        const fullNumberValue = Math.round(populationValue); // Rounds to nearest integer

                        $("#ClusterHouseholdPolution").val(fullNumberValue.toString());
                        //$(".multiple").multiselect("rebuild");

                    } catch (error) {
                        console.error('Error setting population value:', error);

                        $('#ClusterHouseholdPolution').val('0'); // Set default value on error

                    }

                });



        } else {
            $('#ClusterHouseholdPolution').val('0');
        }
    });




    $(document).on("change", ".get-multiplestatedistricts", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Data/GetMultipleDistrictsByState/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#DistrictIds").append($('<option></option>').val(this.id).html(this.name));
                    });
                    $(".multiple").multiselect("rebuild");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#DistrictIds").val([]);
            $("#DistrictIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#DistrictIds").trigger('change');
        }
    });

    $(document).on("change", ".get-multipledistricts", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Data/GetMultipleDistricts/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#DistrictIds").append($('<option></option>').val(this.id).html(this.name));
                    });
                    $(".multiple").multiselect("rebuild");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#DistrictIds").val([]);
            $("#DistrictIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#DistrictIds").trigger('change');
        }
    });

    $(document).on("change", ".get-multipleregistrationcentres", function (e) {
        const selected = $(this).val();
        if (selected) { // If no plans are selected then it loads all the points
            var working = "<span id='spin'><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#RegistrationCentreIds").html("");  // Clear existing options
            $(".multiple").multiselect("rebuild");
            console.log("[" + $(this).val() + "]");
            // $("#RegistrationPlanIds").val("[" + $(this).val() + "]");  // Store selected registration plans
            $(this).parent().append(working);

            $.ajax({
                url: "/Data/GetMultipleRegistrationCentres/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#RegistrationCentreIds").append($('<option></option>').val(this.id).html(this.name));
                    });
                    $(".multiple").multiselect("rebuild");  // Update the UI
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();  // Remove loading spinner
                }
            });
        }
    });


    $(document).on("change", ".get-districts", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $("#DistrictId").append("<option value=''> All </option>");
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

    $(document).on("change", ".get-districts-secondary", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictIdSecondary").html("");
            $("#DistrictIdSecondary").append("<option value=''> All </option>");
            $(this).parent().append(working);
            $.ajax({
                url: "/Data/GetDistricts/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#DistrictIdSecondary").append($('<option></option>').val(this.id).html(this.name));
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
                    url: "/Data/GetPlanCentres/" + $(this).val(),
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

    $(document).on("change", ".get-community-centres",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#RegistrationCentreId,#RegistrationPointId").html("");
            $("#RegistrationCentreId,#RegistrationPointId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetCommunityCentres/" + $(this).val(),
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
    $(document).on("change", ".get-registrationplans",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#RegistrationPlanId").html("");
            $("#RegistrationPlanId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetRegistrationPlans/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#RegistrationPlanId").append($('<option></option>').val(this.id).html(this.name));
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
    $(document).on("change", ".get-plan-states",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#StateId").html("");
            $("#StateId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetPlanStates/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#StateId").append($('<option></option>').val(this.id).html(this.name));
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
    $(document).on("change", ".get-plan-districts",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $("#DistrictId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetPlanDistricts/" + $(this).val(),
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
    $(document).on("change", ".get-enumeration-areas",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#EnumerationAreaId").html("");
            $("#EnumerationAreaId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetEnumerationAreas/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#EnumerationAreaId").append($('<option></option>').val(this.id).html(this.name));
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
    $(document).on("change", ".get-enumerators-without-devices",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#EnumeratorId").html("");
            $("#EnumeratorId").append("<option value=''> All </option>");
            const $userType = $("#UserTypeId");
            if ($userType && $userType[0].reportValidity() && $(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetEnumeratorsWithoutDevices/" + $(this).val() + "/" + $("#UserTypeId").val(),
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
        $(document).on("change", ".get-enumerators-by-center",
            function (e) {
                var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
                $("#EnumeratorId").html("");
                $("#EnumeratorId").append("<option value=''> All </option>");
                if ($(this).val()) {
                    $(this).parent().append(working);
                    $.ajax({
                        url: "/Data/GetEnumeratorsByCenter/" + $(this).val(),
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
            return false;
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

    $('.btn-excel').on("click", function () {
        $('#option').val('excel');
    });
    $('.btn-pdf').on("click", function () {
        $('#option').val('pdf');
    });



    var currentPage = window.location.pathname;

    $('.nav-tabs li  a[href^="/"]').each(function () {
        // Check if the href attribute matches the current page URL
        if ($(this).attr('href') === currentPage) {
            // Add the "active" class to the matching link
            $(this).addClass('active');
            $(this).parent().addClass("active");
        }
    });
    //$(".nav-tabs>li.nav-item>a").each(function () {
    //    if (query[0] === this.href) {
    //        $(this).addClass("active");
    //        $(this).parent().addClass("menuactive");
    //    }
    //    if (IsLocalMenuParent(query[0], this.href)) {

    //    }
    //});
    $('.steps li a[href^="/"]').each(function () {
        // Check if the href attribute matches the current page URL
        if ($(this).attr('href') === currentPage) {
            // Add the "active" class to the matching link
            $(this).addClass('active');
            $(this).parent().addClass("active");
        }
    });
    // Reset export type to list (table) on search
    $('.btn-filter').click(function (event) {
        event.preventDefault();
        var parentForm = $(this).closest('form');
        if (parentForm.length) {
            $('input[id="option"]').val("List");
            parentForm.submit();
        }
    });
    $(document).on("change", ".get-cluster-districts", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Registration/Clusters/GetClusterDistricts/[" + $(this).val() + "]",
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#DistrictIds").append($('<option></option>').val(this.id).html(this.name));
                    });
                    $(".multiple").multiselect("rebuild");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#DistrictIds").val([]);
            $("#DistrictIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#DistrictIds").trigger('change');
        }
    });
    $(document).on("change", ".get-plan-regions", function (e) {
        var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
        $("#RegionId").html("");
        $("#RegionId").append("<option value=''> All </option>");
        if ($(this).val() !== "") {
            $(this).parent().append(working);
            $.ajax({
                url: "/Registration/RegistrationPlan/GetPlanRegions/" + $("#RegistrationPlanId").val() + "/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#RegionId").append($('<option></option>').val(this.id).html(this.name));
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
    $(document).on("change", ".get-addable-plan-districts", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Registration/RegistrationPlan/GetAddablePlanDistricts/" + $("#RegistrationPlanStateId").val() + "/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#DistrictIds").append($('<option></option>').val(this.id).html(this.name));
                    });
                    $(".multiple").multiselect("rebuild");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#DistrictIds").val([]);
            $("#DistrictIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#DistrictIds").trigger('change');
        }
    });

    $(document).on("change", ".get-cluster-communities", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#ClusterCommunityIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Registration/Clusters/GetClusterCommunities/" + $("#ClusterIds").val() + "/[" + $(this).val() + "]",
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    setMultiGroupMultiselect(json, "#ClusterCommunityIds");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#ClusterCommunityIds").val([]);
            $("#ClusterCommunityIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#ClusterCommunityIds").trigger('change');
        }
    });
    $(document).on("change", ".get-cluster-unadded-communities", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin'><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CommunityIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Registration/Clusters/GetUnaddedClusterCommunities/" + $("#ClusterId").val() + "/[" + $(this).val() + "]",
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#CommunityIds").append($('<option></option>').val(this.id).html(this.name));
                    });
                    $(".multiple").multiselect("rebuild");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#CommunityIds").val([]);
            $("#CommunityIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#CommunityIds").trigger('change');
        }
    });
    $(document).on("change", ".get-unadded-enumeration-areas", function (e) {
        const selected = $(this).val();
        if (selected && selected.length > 0) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#ClusterCommunityIds").html("");
            $(".multiple").multiselect("rebuild");
            $(this).parent().append(working);
            $.ajax({
                url: "/Registration/RegistrationPlan/GetUnaddedEnumerationAreas/" + $("#RegistrationPlanId").val() + "/[" + $(this).val() + "]",
                dataType: "json",
                crossDomain: true,
                success: function (json) {
                    var data = json;
                    $(data).map(function () {
                        $("#ClusterCommunityIds").append($('<option></option>').val(this.id).html(this.name));
                    });
                    $(".multiple").multiselect("rebuild");
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                complete: function () {
                    $("#spin").remove();
                }
            });
        } else {
            $("#ClusterCommunityIds").val([]);
            $("#ClusterCommunityIds option").remove();
            $(".multiple").multiselect("rebuild");
            $("#ClusterCommunityIds").trigger('change');
        }
    });
    // $('.form-select:not([multiple])').select2();
    document.querySelectorAll("td .dropdown").forEach(dropdown => {
        const items = dropdown.querySelectorAll(".dropdown-menu .list-group li a");

        if (items.length === 0) {
            const btn = dropdown.querySelector("button");
            btn.disabled = true;
            //btn.classList.add("disabled");
            btn.setAttribute('data-bs-toggle', 'tooltip');
            btn.setAttribute('data-bs-title', 'No actions available');
        }
    });

    $(".auto-page-size").change(function () {
        // Get the current querystring params
        const url = new URL(window.location.href);

        // Set or replace the pageSize parameter
        url.searchParams.set("pageSize", $(this).val());

        // Always reset to first page when page size changes
        url.searchParams.set("page", 1);

        // Redirect with all query params intact
        window.location.href = url.toString();
    });
});
