using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ContextProviderData")]
	public class ContextProvider : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ContextProvider";

		public ContextProvider(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

