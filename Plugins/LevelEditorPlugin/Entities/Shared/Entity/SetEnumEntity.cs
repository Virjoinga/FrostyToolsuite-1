using LevelEditorPlugin.Library;
using FrostySdk;
using System;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "SetEnumEntityData")]
	public class SetEnumEntity : ExplicitEnumTypeLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SetEnum";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Events
		{
			get
			{
				List<ConnectionDesc> outEvents = new List<ConnectionDesc>();
				string[] names = Enum.GetNames(enumType);

				for (int i = 0; i < Data.InputEvents.Count; i++)
				{
					outEvents.Add(new ConnectionDesc() { Name = $"Set_{names[i]}", Direction = Direction.In });
				}

				return outEvents;
			}
		}
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Out", Direction.Out)
			};
		}

		public SetEnumEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
