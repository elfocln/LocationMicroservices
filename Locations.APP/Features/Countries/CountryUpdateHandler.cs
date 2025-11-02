using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Locations.APP.Domain;

namespace Locations.APP.Features.Countries
{
    /// <summary>
    /// Represents a request model (DTO: Data Trasfer Object) to update an existing Group entity.
    /// Inherits from <see cref="Request"/> and implements <see cref="IRequest{CommandResponse}"/> for MediatR integration.
    /// </summary>
    public class CountryUpdateRequest : Request, IRequest<CommandResponse>
    {
        /// <summary>
        /// The new title for the group.
        /// This property is required and limited to 100 characters.
        /// Data annotations ensure validation at the model binding level.
        /// </summary>
        [Required, StringLength(100)]
        public string CountryName { get; set; }
    }

    /// <summary>
    /// Handles the update operation for an existing group if any group excluding the current updated one doesn't exist.
    /// Inherits from <see cref="ServiceBase"/> to utilize common service functionality such as 
    /// culture management and returning success / error command responses.
    /// Implements <see cref="IRequestHandler{CountryUpdateRequest, CommandResponse}"/> for MediatR request handling.
    /// </summary>
    public class CountryUpdateHandler : ServiceBase, IRequestHandler<CountryUpdateRequest, CommandResponse>
    {
        private readonly LocationsDb _db;

        /// <summary>
        /// Initializes a new instance of the <see cref="CountryUpdateHandler"/> class.
        /// </summary>
        /// <param name="db">The database context for accessing group entity data.</param>
        public CountryUpdateHandler(LocationsDb db)
        {
            _db = db;
        }

        /// <summary>
        /// Handles the update logic for an existing group.
        /// Checks for duplicate group titles (case-sensitive, trimmed), ensures the group with same title
        /// excluding the current updated one doesn't exist, and updates its title.
        /// Returns a <see cref="CommandResponse"/> indicating success or error with a result message and optionally entity ID.
        /// </summary>
        /// <param name="request">The group update request containing the group ID and new title.</param>
        /// <param name="cancellationToken">Token for cancelling the async operation.</param>
        /// <returns>A <see cref="CommandResponse"/> with the result of the operation.</returns>
        public async Task<CommandResponse> Handle(CountryUpdateRequest request, CancellationToken cancellationToken)
        {
            // If any other group (excluding the current one) already has the same title (case-sensitive, trimmed), don't update.
            // This prevents duplicate group names in the database.
            if (await _db.Countries.AnyAsync(countryEntity => countryEntity.Id != request.Id
                && countryEntity.CountryName == request.CountryName.Trim(), cancellationToken))
                return Error("Group with the same title exists!");

            // Attempt to find the group entity by its ID, if not found return error command response with message.
            var entity = await _db.Countries.FindAsync(request.Id, cancellationToken);
            if (entity is null)
                return Error("Countryname not found!");

            // Update the group's title with the new value (trimmed for consistency).
            entity.CountryName = request.CountryName.Trim(); // since request.Title has required data annotation and can't be null, assign request.Title's trimmed value

            // Mark the entity as modified in the context.
            _db.Countries.Update(entity); // _db.Update(entity); can also be written

            // Persist the changes to the database asynchronously by using Unit of Work (all changes made to the DbSets will be commited to the database once).
            await _db.SaveChangesAsync(cancellationToken);

            // Return a success response indicating the group was updated, including the entity's ID.
            return Success("Group updated successfully.", entity.Id);
        }
    }
}