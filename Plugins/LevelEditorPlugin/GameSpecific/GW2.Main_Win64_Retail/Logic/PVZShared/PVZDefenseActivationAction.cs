using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZDefenseActivationActionData")]
	public class PVZDefenseActivationAction : PVZCommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZDefenseActivationAction";

		public PVZDefenseActivationAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

