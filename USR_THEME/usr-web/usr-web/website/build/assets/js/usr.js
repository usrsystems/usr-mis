(function ($) {
	class NodeToArrayConverter {
		constructor(nodeListVal) {
			this.nodeListVal = nodeListVal;
		}

		get arrayList() {
			return this.converter();
		}

		converter() {
			return Array.prototype.slice.call(this.nodeListVal);
		}
	}

	class AspectRatioOnSVG {
		constructor($, el) {
			this.$ = $;
			this.el = el;
			this.svgParent = ".svg-scaler";
		}

		get ratio() {
			return this.createRatio();
		}

		createRatio() {
			if (this.$(this.el).closest(this.svgParent).length > 0) {
				let svgEl = this.el,
					svgElViewBox = svgEl.getAttribute("viewBox"),
					svgElViewBoxArray =
						svgElViewBox.search(",") === -1
							? svgElViewBox.split(" ")
							: svgElViewBox.split(","),
					svgWidth = svgElViewBoxArray[2],
					svgHeight = svgElViewBoxArray[3],
					svgRatio = (100 * svgHeight) / svgWidth;

				this.$(svgEl)
					.closest(this.svgParent)
					.css({
						paddingBottom: svgRatio + "%",
					});
			}
		}
	}

	class CustomSelect {
		constructor(customSelectEl) {
			this.customSelectEl = customSelectEl;
		}

		get customSelectSetUp() {
			this.createCustomSelect();
		}

		createCustomSelect() {
			const $customSelectWrap = $(this.customSelectEl).wrap(
				"<div class='js-select-wrap'/>"
			);

			const customSelectSettings = {
				default: {},
				custom: {},
				get combinedSettings() {
					return $.extend({}, this.default, this.custom);
				},
			};

			$customSelectWrap.append('<div class="original-select d-none"/>');

			$customSelectWrap
				.find(".original-select")
				.append($(this.customSelectEl).clone());

			const $selectizeControl = $(this.customSelectEl).selectize(
				customSelectSettings.combinedSettings
			);

			const selectizeInstance = $selectizeControl[0].selectize;

			if (selectizeInstance.settings.dropdownDirection === "up") {
				let $control = selectizeInstance.$control;
				let offset =
					selectizeInstance.settings.dropdownParent === "body"
						? $control.offset()
						: $control.position();

				selectizeInstance.$dropdown.css({
					width: $control.outerWidth(),
					left: offset.left,
					bottom: "calc(100% + 4px)",
				});
				selectizeInstance.$dropdown.addClass(
					"direction-" + selectizeInstance.settings.dropdownDirection
				);
				selectizeInstance.$control.addClass(
					"direction-" + selectizeInstance.settings.dropdownDirection
				);
				selectizeInstance.$wrapper.addClass(
					"direction-" + selectizeInstance.settings.dropdownDirection
				);
			}
		}
	}

	class DatePicker {
		constructor(datePickerInputEl) {
			this.datePickerInputEl = datePickerInputEl;
		}

		get datePickerSetup() {
			this.createDatePicker();
		}

		createDatePicker() {
			const $datePickerInputElWrap = $(this.datePickerInputEl).closest(
				".js-datepicker-wrap"
			);

			if ($datePickerInputElWrap.length) {
				// Date Picker Custom Options Attr
				const customOptionsDataAttr = $datePickerInputElWrap.attr(
					"data-datepicker-customization-id"
				);

				// Date Picker Custom Options
				const customOptionsData = !customOptionsDataAttr
					? {}
					: {
							mode: "range",
					  };

				const datePickerSettings = {
					default: {
						enableTime: false,
						dateFormat: "M d, Y",
						onDayCreate: function (dObj, dStr, fp, dayElem) {
							$(dayElem).wrapInner('<span class="flatpickr-day-text"/>');
						},
						onChange: function (selectedDates, dateStr, instance) {
							const element = instance.element;

							const datePickerPlaceholder = $(element)
								.closest(".js-datepicker-wrap")
								.find(".datepicker-placeholder");

							// Fix bug where error classes are not removed when time has been selected
							if (
								$(element).closest(".js-form-validate").length &&
								element.hasAttribute("required")
							) {
								element.classList.remove("error");
								element.classList.add("valid");
								element.nextSibling.style.display = "none";
							}

							// With Custom PLaceholder Functionality
							if (datePickerPlaceholder.length) {
								datePickerPlaceholder
									.find(".datepicker-placeholder-text")
									.text(dateStr);
							}
						},
					},
					custom: customOptionsData,
					get combinedSettings() {
						return $.extend({}, this.default, this.custom);
					},
				};

				flatpickr(this.datePickerInputEl, datePickerSettings.combinedSettings);
			}
		}
	}

	class IntlTelInputDropdownSetUp {
		constructor(intlTelInputEl) {
			this.intlTelInputEl = intlTelInputEl;
		}

		get intlTelInputDropdown() {
			return this.createCountryDropDown();
		}

		createCountryDropDown() {
			const globalCountryData = window.intlTelInputGlobals.getCountryData();

			const intlTelInputEl = this.intlTelInputEl;

			const $intlTelInputElWrap =
				$(intlTelInputEl).closest(".js-intl-tel-wrap");

			if ($intlTelInputElWrap.length) {
				const intlTelCustomOptionsAttr = $intlTelInputElWrap.attr(
					"data-intl-tel-settings"
				);

				const intlTelCustomOptions = !intlTelCustomOptionsAttr
					? {}
					: JSON.parse(intlTelCustomOptionsAttr);

				const intlTelSettings = {
					default: {
						separateDialCode: true,
						utilsScript: intlTelInputUtils,
						preferredCountries: ["so", "ke"],
						customContainer: $(intlTelInputEl).hasClass("form-control-lean")
							? "custom-iti-lean"
							: "",
					},
					custom: intlTelCustomOptions,
					get combinedSettings() {
						return $.extend({}, this.default, this.custom);
					},
				};

				const itiInit = intlTelInput(
					intlTelInputEl,
					intlTelSettings.combinedSettings
				);
			}
		}
	}

	class DragDrop {
		constructor(dragDropEl) {
			this.dragDropEl = dragDropEl;
		}

		get dragDropSetup() {
			this.createDragDrop();
		}

		createDragDrop() {
			const dropZonePreviewTemplate = `<div class="dz-preview dz-file-preview d-block mt-6"> 

  <div class="d-flex align-items-center">
    <div class="dz-image flex-shrink-0"><img data-dz-thumbnail /></div>
    
    <div class="dz-details flex-grow-1 ms-3 me-7">
      <div class="dz-filename fs-6 mb-1"><span data-dz-name></span></div>
      <div class="dz-size fs-7 text-gray-600"><span data-dz-size></span></div>
    </div>
  </div>

  <div class="dz-progress progress my-4">
    <span class="dz-upload progress-bar bg-success" data-dz-uploadprogress></span>
  </div>  
  
  <div class="dz-error-message bg-danger"><span data-dz-errormessage></span></div>

  <div class="dz-success-mark text-success">
    <i class="bi bi-check-circle"></i>
  </div>

  <div class="dz-error-mark text-danger">
    <i class="bi bi-dash-circle"></i>
  </div>
</div>`;

			const dropZoneSettings = {
				default: {
					url: "/",
					addRemoveLinks: true,
					previewTemplate: dropZonePreviewTemplate,
					dictRemoveFile:
						"<span class='fs-5 text-gray-600'><i class='bi bi-trash3 cursor-pointer'></i></span>",
				},
				custom: {},
				get combinedSettings() {
					return $.extend({}, this.default, this.custom);
				},
			};

			const dropZone = new Dropzone(
				this.dragDropEl,
				dropZoneSettings.combinedSettings
			);

			// File size conversion
			Dropzone.prototype.filesize = function (bytes) {
				let selectedSize = 0;
				let selectedUnit = "b";
				let units = ["kb", "mb", "gb", "tb"];

				if (Math.abs(bytes) < parseInt(this.options.filesizeBase)) {
					selectedSize = bytes;
				} else {
					var u = -1;
					do {
						bytes /= parseInt(this.options.filesizeBase);
						++u;
					} while (
						Math.abs(bytes) >= parseInt(this.options.filesizeBase) &&
						u < units.length - 1
					);

					selectedSize = bytes.toFixed(1);
					selectedUnit = units[u];
				}

				return `<strong>${selectedSize}</strong> ${this.options.dictFileSizeUnits[selectedUnit]}`;
			};
		}
	}

	let $document = $(document);

	let app = {
		init: function () {
			$document.ready(
				this.bgImgs(),
				this.carousel(),
				this.dropzone(),
				this.customSelectField(),
				this.intlTelInput(),
				this.sideMenu()
			);
		},
		bgImgs: function () {
			const bgImgsEls = document.querySelectorAll(".bg-img");

			if (bgImgsEls.length) {
				const bgImgsArray = new NodeToArrayConverter(bgImgsEls).arrayList;

				bgImgsArray.forEach((bgImg) => {
					let $img = $(bgImg).find("img"),
						imgUrl = $img.attr("src");

					$(bgImg).css({
						backgroundImage: `url("${imgUrl}")`,
					});

					$img.hide();
				});
			}
		},
		carousel: function () {
			const carouselEls = document.querySelectorAll(".js-carousel");

			if (carouselEls.length) {
				const carouselElsArray = new NodeToArrayConverter(carouselEls)
					.arrayList;

				carouselElsArray.forEach((carouselEl) => {
					const $carouselElWrap = $(carouselEl).closest(".js-carousel-wrapper");

					if ($carouselElWrap.length) {
						const carouselPagination =
							$carouselElWrap.find(".swiper-pagination")[0];

						const carouselPrevNav = $carouselElWrap.find(
							".carousel-button-prev"
						)[0];

						const carouselNextNav = $carouselElWrap.find(
							".carousel-button-next"
						)[0];

						const carouselSettings = {
							default: {
								navigation: {
									nextEl: carouselNextNav,
									prevEl: carouselPrevNav,
								},
								pagination: {
									el: carouselPagination,
									type: "bullets",
									clickable: true,
								},
								autoplay: {
									delay: 5000,
								},
								slidesPerView: 1,
								spaceBetween: 32,
								breakpoints: {
									576: {
										slidesPerView: 2,
									},
									992: {
										slidesPerView: 3,
									},
								},
							},
							custom: {},
							get combinedSettings() {
								return $.extend({}, this.default, this.custom);
							},
						};

						const swiperCarousel = new Swiper(
							carouselEl,
							carouselSettings.combinedSettings
						);
					}
				});
			}
		},
		customSelectField: function () {
			const customSelects = document.querySelectorAll(".js-select");

			if (customSelects.length) {
				const customSelectsArray = new NodeToArrayConverter(customSelects)
					.arrayList;

				customSelectsArray.forEach((customSelect) => {
					new CustomSelect(customSelect).customSelectSetUp;
				});
			}
		},
		dropzone: function () {
			const dropZoneEls = document.querySelectorAll(".js-dropzone");

			if (dropZoneEls.length) {
				const dropZoneElsArray = new NodeToArrayConverter(dropZoneEls)
					.arrayList;

				dropZoneElsArray.forEach((dropZoneEl) => {
					// Dropzone Instance
					new DragDrop(dropZoneEl).dragDropSetup;
				});
			}
		},
		intlTelInput: function () {
			const intlTelInputs = document.querySelectorAll(".js-intl-tel");

			if (intlTelInputs.length) {
				const intlTelInputArray = new NodeToArrayConverter(intlTelInputs)
					.arrayList;

				intlTelInputArray.forEach((intlTelInputEl) => {
					new IntlTelInputDropdownSetUp(intlTelInputEl).intlTelInputDropdown;
				});
			}
		},
		sideMenu: function () {
			const body = document.body;
			const openSideMenu = document.querySelector(".side-menu-open");
			const closeSideMenuEl = document.querySelector(".side-menu-close");
			const toggleMenu = {
				open: () => {
					$(body).addClass("side-menu-opened");
				},
				close: () => {
					$(body).removeClass("side-menu-opened");
				},
			};

			// Trigger Menu Open
			$(openSideMenu).on("click", function () {
				toggleMenu.open();
			});

			// Trigger Menu Close
			$(closeSideMenuEl).on("click", function () {
				toggleMenu.close();
			});

			$(document).click(function (e) {
				if (e.target == document.querySelector(".page-wrapper")) {
					toggleMenu.close();
				}
			});
		},
	};

	app.init();
})(jQuery);
