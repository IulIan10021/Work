window.workplanCalendar = (function () {

    let calendarInstance = null;
    let currentHostId = null;
    let currentMonth = null;

    function toBackgroundEvents(days) {
        return (days || []).map(d => ({
            start: d,
            allDay: true,
            display: "background",
            classNames: ["wp-selected"]
        }));
    }

    return {
        init: function (hostId, initialDate, plannedDays, dotnetHelper) {

            const host = document.getElementById(hostId);
            if (!host) {
                console.error("Calendar host not found:", hostId);
                return;
            }

            // distruge calendarul vechi
            if (calendarInstance && currentHostId === hostId) {
                try { calendarInstance.destroy(); } catch {}
                calendarInstance = null;
            }

            currentHostId = hostId;
            currentMonth = initialDate.substring(0, 7); // yyyy-MM

            host.innerHTML = "";

            calendarInstance = new FullCalendar.Calendar(host, {

                // IMPORTANT
                initialView: "dayGridMonth",
                initialDate: initialDate,
                height: "auto",

                // fara week
                headerToolbar: {
                    left: "prev,next today",
                    center: "title",
                    right: ""          // <<< fara week buttons
                },

                // coloreaza zilele din DB
                events: toBackgroundEvents(plannedDays),

                // nu permite selectarea altor luni
                dateClick: async function (info) {

                    // blocam zilele din afara lunii selectate
                    if (!info.dateStr.startsWith(currentMonth)) {
                        return;
                    }

                    const dateStr = info.dateStr;

                    // trimite la C#
                    await dotnetHelper.invokeMethodAsync("OnTogglePlanDay", dateStr);

                    // UI instant (toggle culoare)
                    const wasSelected = calendarInstance.getEvents().some(ev =>
                        ev.display === "background" && ev.startStr === dateStr
                    );

                    if (wasSelected) {
                        calendarInstance.getEvents().forEach(ev => {
                            if (ev.display === "background" && ev.startStr === dateStr)
                                ev.remove();
                        });
                    } else {
                        calendarInstance.addEvent({
                            start: dateStr,
                            allDay: true,
                            display: "background",
                            classNames: ["wp-selected"]
                        });
                    }
                }
            });

            calendarInstance.render();
            console.log("Monthly workplan calendar ready");
        }
    };
})();
