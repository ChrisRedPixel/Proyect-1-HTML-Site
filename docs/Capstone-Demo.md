# Capstone delivery checklist

Complete the live URL and workflow run references in the README and acceptance matrix before recording. Prepare synthetic accounts representing an ordinary Participant, an Organizer, another Organizer, and an Administrator. Use at least 11 upcoming Published events to show page navigation.

## Demo video, 5–7 minutes

1. Show the clone, restore, build and test results.
2. Show the passed CI job and the successful GitHub Actions deployment.
3. On the deployed HTTPS URL, browse, search and filter events, page through results, and open Details.
4. Create and sign in to a Participant account. Open a protected page, register for an event, check remaining capacity, cancel the registration, and show the released space. Sign out.
5. As an Organizer, create a draft, publish, edit, cancel and delete an eligible draft. Show the roster, current count and remaining capacity.
6. As an Administrator, grant and remove Organizer access, create/edit/delete an unused category, page through events across owners and cancel an eligible event.

## Code walkthrough video, 10–15 minutes

- Trace one successful registration through the form POST, middleware, Identity, antiforgery, controller, eligibility, Event-row lock, insert and updated count.
- Explain the duplicate-registration refusal and the database uniqueness constraint, then show that the saved count did not increase.
- Show an Organizer denied access to a different Organizer’s draft on the deployed site. Explain ownership filtering and the generic 404 response.

Use readable IDE/browser screen sharing and webcam picture-in-picture for the walkthrough. Explain the code in your own words. Deliver the public GitHub link and both public or unlisted YouTube links with reviewed captions.
