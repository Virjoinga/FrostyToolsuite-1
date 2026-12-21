using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConnectivityEntityData")]
	public class ConnectivityEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Connectivity";

		public ConnectivityEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

