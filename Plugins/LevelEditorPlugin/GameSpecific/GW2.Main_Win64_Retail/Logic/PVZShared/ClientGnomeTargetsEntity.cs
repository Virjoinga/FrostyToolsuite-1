using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientGnomeTargetsEntityData")]
	public class ClientGnomeTargetsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientGnomeTargets";

		public ClientGnomeTargetsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

