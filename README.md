# Linear Data Structures Assignment

## Part 1: Research

### When would you use a linked list?
A linked list is a great choice when you need to frequently insert or delete elements from the middle of a collection, since you can do so without shifting other elements like you would in an array. For example, if you were building a music playlist where songs are constantly being added or removed in any position, a linked list would be more efficient than an array because it only requires updating a few pointers rather than reorganizing the entire structure.

### Difference between a Stack and a Queue
A stack follows **LIFO** (Last In, First Out) ordering — the last item added is the first one removed, like a stack of plates. A queue follows **FIFO** (First In, First Out) ordering — the first item added is the first one removed, like a line of people waiting at a checkout.

### When would a developer use a Stack?
A developer would use a stack when implementing an **undo/redo** feature in a text editor. Every action a user takes gets pushed onto the stack, and when they press Ctrl+Z, the most recent action is popped off and reversed. This naturally fits the LIFO behavior of a stack.

### When would a developer use an array rather than a list?
A developer would use an array when the size of the collection is fixed and known ahead of time, and when they need fast random access to elements by index — for example, storing the pixel color values of an image, where you frequently need to jump directly to a specific pixel position without iterating through the whole collection.

---

## Part 2: Coding

See `Program.cs` for all three coding exercises:

- **Exercise 2** — Read N integers from the console and print them in reverse using `Stack<int>`
- **Exercise 7** — Count occurrences of each integer in an array using a dictionary
- **Exercise 9** — Generate the first 50 elements of a sequence using `Queue<int>`
