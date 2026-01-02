(function () {
	"use strict";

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

	const app = {
		init: function () {
			document.addEventListener("DOMContentLoaded", function () {
				app.accordion();
				app.sideMenu();
			});
		},
		accordion: function () {
			document.querySelectorAll(".accordionHeader").forEach((button) => {
				button.addEventListener("click", () => {
					const accordionItem = button.parentElement;
					const content = accordionItem.querySelector(".accordionContent");
					const isVisible = content.style.maxHeight;

					// Close all accordion items
					document.querySelectorAll(".accordionContent").forEach((item) => {
						item.style.maxHeight = null;
						item.classList.remove("show");
					});

					// Open the clicked accordion item if it wasn't already open
					if (!isVisible) {
						content.style.maxHeight = content.scrollHeight + "px";
						content.classList.add("show");
					}
				});
			});
		},
		sideMenu: function () {
			const body = document.body;
			const toggleSideMenuEl = document.querySelector(".sideNavToggle");
			const toggleMenu = () => {
				body.classList.toggle("sideMenuOpened");
			};

			toggleSideMenuEl &&
				toggleSideMenuEl.addEventListener("click", function () {
					toggleMenu();
				});
		},
	};

	app.init();
})();
