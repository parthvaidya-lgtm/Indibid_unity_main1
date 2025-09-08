using System.Collections.Generic;
using com.indibid.runner;
using UnityEngine;

public interface ISequenceGenerator
{

    public string SeedValue { get; set; }

    public object GenerateSequence();
}
