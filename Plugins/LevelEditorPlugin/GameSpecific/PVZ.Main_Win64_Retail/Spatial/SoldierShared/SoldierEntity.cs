using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierEntityData")]
	public class SoldierEntity : CharacterEntity
	{
		public new dynamic Data => data;

		public SoldierEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

