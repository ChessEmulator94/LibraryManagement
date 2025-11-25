## YOUR TASKS

### Task 1: Complete Book Aggregate
1. Implement the three `Decide` methods in `Book.cs`
2. Implement the three `When` methods in `Book.cs`
3. Follow the business rules in the comments
4. Use the `Result<T>` pattern for validation

### Task 2: Add Tests
Complete the test cases in `BookTests.cs`:
- `BorrowBook_ShouldFail_WhenBookIsAlreadyBorrowed`
- `ReturnBook_ShouldSucceed_WhenBorrowedByCorrectMember`
- `ReturnBook_ShouldFail_WhenReturnedByWrongMember`

### Task 3: New Feature - Reserve Book
1. Add `BookReserved` event to `Events.cs`
2. Add `ReserveBook` command to `Commands.cs`
3. Add `Decide(ReserveBook)` method to `Book.cs`
4. Add `When(BookReserved)` method to `Book.cs`
5. Add handler method to `BookCommandHandler.cs`
6. Add API endpoint to `Program.cs`
7. Add test: `ReserveBook_ShouldSucceed_WhenBookIsAvailable`