
    (function () {
        var checkbox = document.getElementById("Terms");
    var button = document.querySelector("button[type='submit']");
    function toggle() {button.disabled = !checkbox.checked; }
    if (checkbox && button) {
        toggle();
    checkbox.addEventListener("change", toggle);
        }
    })();

// Initialization for ES Users
import { Dropdown, Ripple, initMDB } from "mdb-ui-kit";

initMDB({ Dropdown, Ripple });
