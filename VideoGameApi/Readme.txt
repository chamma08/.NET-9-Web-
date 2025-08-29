Install Scalar 
add it to program.cs file

	// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapScalarApiReference();
        app.MapOpenApi();
    }

https://localhost:7179/scalar/v1